using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.Tcmr;

public class LichTcmrService(IAppDbContext db) : ILichTcmrService
{
    public Task<List<LichTcmrResponse>> LayDanhSachAsync(CancellationToken ct = default) =>
        db.LichTiemChuongTrinh.Where(l => l.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr)
            .OrderBy(l => l.DoTuoiThang).ThenBy(l => l.Vaccine.TenVaccine).ThenBy(l => l.MuiThu)
            .Select(l => new LichTcmrResponse(l.MaLichCt, l.MaVaccine, l.Vaccine.TenVaccine, l.MuiThu, l.DoTuoiThang, l.BatBuoc, l.GhiChu))
            .ToListAsync(ct);

    public async Task<string> TaoAsync(LuuLichTcmrRequest request, CancellationToken ct = default)
    {
        var maChuongTrinh = await KiemTraVaccineTcmrAsync(request.MaVaccine, ct);
        await KiemTraTrungMuiAsync(request, null, ct);
        await CanhBaoDoTuoiAsync(request, ct);

        var lich = new LichTiemChuongTrinh { MaChuongTrinh = maChuongTrinh };
        GanDuLieu(lich, request);
        db.LichTiemChuongTrinh.Add(lich);
        await db.SaveChangesAsync(ct);
        return lich.MaLichCt;
    }

    public async Task CapNhatAsync(string maLichCt, LuuLichTcmrRequest request, CancellationToken ct = default)
    {
        var lich = await TimAsync(maLichCt, ct);
        if (request.MaVaccine != lich.MaVaccine || request.MuiThu != lich.MuiThu)
            throw new BadRequestException(
                "Không thể đổi vaccine hoặc mũi thứ vì chúng là một phần mã lịch. Hãy xóa và tạo dòng lịch mới.");
        await KiemTraVaccineTcmrAsync(request.MaVaccine, ct);
        await KiemTraTrungMuiAsync(request, maLichCt, ct);
        await CanhBaoDoTuoiAsync(request, ct);

        GanDuLieu(lich, request);
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maLichCt, CancellationToken ct = default)
    {
        db.LichTiemChuongTrinh.Remove(await TimAsync(maLichCt, ct));
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Hỗ trợ ----------------

    /// <summary>
    /// Lịch quốc gia thường nằm trong khoảng tuổi cấp phép của vắc xin; lệch thường là nhập nhầm.
    /// Không chặn cứng vì có trường hợp được chỉ đạo tiêm ngoài khoảng tuổi (ví dụ chống dịch) – yêu cầu xác nhận.
    /// </summary>
    private async Task CanhBaoDoTuoiAsync(LuuLichTcmrRequest r, CancellationToken ct)
    {
        if (r.BoQuaCanhBao) return;
        var v = await db.Vaccine.Where(x => x.MaVaccine == r.MaVaccine)
            .Select(x => new
            {
                x.TenVaccine, x.DoTuoiTu, x.DoTuoiDen,
                TuoiToiThieuMui = x.DsPhacDoTiem.Where(p => p.MuiThu == r.MuiThu).Select(p => p.DoTuoiToiThieu).FirstOrDefault(),
            })
            .FirstAsync(ct);
        var canhBao = new List<string>();
        if ((v.DoTuoiTu is { } tu && r.DoTuoiThang < tu) || (v.DoTuoiDen is { } den && r.DoTuoiThang > den))
            canhBao.Add($"{v.TenVaccine} được dùng {DoTuoiQuyTac.MoTa(v.DoTuoiTu, v.DoTuoiDen)}, "
                        + $"nhưng mũi {r.MuiThu} đặt lúc {DoTuoiQuyTac.Thang(r.DoTuoiThang)}.");
        if (v.TuoiToiThieuMui is { } toiThieu && r.DoTuoiThang < toiThieu)
            canhBao.Add($"Phác đồ của {v.TenVaccine} quy định mũi {r.MuiThu} tiêm từ {DoTuoiQuyTac.Thang(toiThieu)}, "
                        + $"lịch đang đặt lúc {DoTuoiQuyTac.Thang(r.DoTuoiThang)}.");
        if (canhBao.Count > 0) throw new CanhBaoException(canhBao);
    }

    private async Task<LichTiemChuongTrinh> TimAsync(string maLichCt, CancellationToken ct) =>
        await db.LichTiemChuongTrinh.FirstOrDefaultAsync(
            l => l.MaLichCt == maLichCt && l.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr, ct)
        ?? throw new NotFoundException("Không tìm thấy mũi tiêm trong lịch TCMR.");

    /// <summary>Vắc xin phải thuộc chương trình TCMR; trả mã chương trình đó.</summary>
    private async Task<string> KiemTraVaccineTcmrAsync(string maVaccine, CancellationToken ct) =>
        await db.Vaccine.Where(v => v.MaVaccine == maVaccine && v.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr)
            .Select(v => (string?)v.MaChuongTrinh).FirstOrDefaultAsync(ct)
        ?? throw new BadRequestException("Vắc xin không thuộc chương trình tiêm chủng mở rộng.",
            new Dictionary<string, string[]> { ["maVaccine"] = ["Chọn vắc xin thuộc chương trình TCMR."] });

    private async Task KiemTraTrungMuiAsync(LuuLichTcmrRequest request, string? boQua, CancellationToken ct)
    {
        if (await db.LichTiemChuongTrinh.AnyAsync(
                l => l.MaVaccine == request.MaVaccine && l.MuiThu == request.MuiThu && l.MaLichCt != boQua, ct))
            throw new ConflictException($"Lịch TCMR đã có mũi {request.MuiThu} của vắc xin này.");
    }

    private static void GanDuLieu(LichTiemChuongTrinh l, LuuLichTcmrRequest r)
    {
        l.MaVaccine = r.MaVaccine;
        l.MuiThu = r.MuiThu;
        l.DoTuoiThang = r.DoTuoiThang;
        l.BatBuoc = r.BatBuoc;
        l.GhiChu = string.IsNullOrWhiteSpace(r.GhiChu) ? null : r.GhiChu.Trim();
    }
}
