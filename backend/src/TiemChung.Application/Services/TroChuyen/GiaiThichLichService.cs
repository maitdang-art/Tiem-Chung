using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.GiaiThichLich;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.TroChuyen;

public class GiaiThichLichService(
    IAppDbContext db, ICurrentUser currentUser, IHoSoService hoSoService, ILichTiemRuleEngine ruleEngine, ITroLyAiService troLyAi)
    : IGiaiThichLichService
{
    private const int SoLanLichSu = 10;

    public async Task<GiaiThichLichResponse> TaoAsync(string maHoSo, TaoGiaiThichLichRequest request, CancellationToken ct = default)
    {
        await hoSoService.KiemTraQuyenAsync(maHoSo, ct);
        if (request.MaCuocTroChuyen is { } maCuoc) await KiemTraCuocTroChuyenAsync(maCuoc, ct);
        await KiemTraTanSuatAsync(maHoSo, ct);

        // Rule Engine quyết định lịch; AI chỉ diễn giải kết quả này
        List<MuiTiemDeXuatResponse> lich =
        [
            .. await ruleEngine.LichTcmrAsync(maHoSo, ct: ct),
            .. await ruleEngine.MuiTiepTheoDichVuAsync(maHoSo, ct: ct),
        ];
        var goiY = NguCanhLichTiem.ChonMuiGoiY(lich);
        var giaiThich = await troLyAi.GiaiThichLichAsync(maHoSo, lich, ct);

        var bayGio = DateTime.UtcNow;
        db.KetQuaGoiYLich.AddRange(goiY.Select(m => new KetQuaGoiYLich
        {
            MaHoSo = maHoSo, MaCuocTroChuyen = request.MaCuocTroChuyen, MaVaccine = m.MaVaccine, MuiThu = m.MuiThu,
            NgayGoiY = m.NgayDuKien, GiaiThichAi = giaiThich, NgayTao = bayGio,
        }));
        await db.SaveChangesAsync(ct);

        return new GiaiThichLichResponse(bayGio, maHoSo, request.MaCuocTroChuyen, giaiThich,
            goiY.Select(m => new MuiGoiYResponse(m.MaVaccine, m.TenVaccine, m.ThuocTcmr, m.MuiThu, m.NgayDuKien, m.TrangThai, m.GhiChu))
                .ToList());
    }

    public async Task<List<GiaiThichLichResponse>> LayLichSuAsync(string maHoSo, CancellationToken ct = default)
    {
        await hoSoService.KiemTraQuyenAsync(maHoSo, ct);
        var cacLan = await db.KetQuaGoiYLich.Where(k => k.MaHoSo == maHoSo)
            .Select(k => k.NgayTao).Distinct()
            .OrderByDescending(n => n).Take(SoLanLichSu)
            .ToListAsync(ct);
        var dong = await db.KetQuaGoiYLich.Where(k => k.MaHoSo == maHoSo && cacLan.Contains(k.NgayTao))
            .OrderBy(k => k.NgayGoiY).ThenBy(k => k.Vaccine.TenVaccine)
            .Select(k => new
            {
                k.NgayTao, k.MaCuocTroChuyen, k.GiaiThichAi,
                Mui = new MuiGoiYResponse(k.MaVaccine, k.Vaccine.TenVaccine,
                    k.Vaccine.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr, k.MuiThu, k.NgayGoiY, null, null),
            })
            .ToListAsync(ct);

        // Các dòng của cùng một lần giải thích có chung thời điểm tạo
        return dong.GroupBy(d => d.NgayTao)
            .OrderByDescending(g => g.Key)
            .Select(g => new GiaiThichLichResponse(
                g.Key, maHoSo, g.First().MaCuocTroChuyen, g.First().GiaiThichAi ?? string.Empty, g.Select(d => d.Mui).ToList()))
            .ToList();
    }

    private async Task KiemTraCuocTroChuyenAsync(string maCuocTroChuyen, CancellationToken ct)
    {
        var ma = currentUser.Id;
        if (!await db.CuocTroChuyen.AnyAsync(c => c.MaCuocTroChuyen == maCuocTroChuyen && c.MaTaiKhoan == ma, ct))
            throw new NotFoundException("Không tìm thấy cuộc trò chuyện.");
    }

    /// <summary>Mỗi lần giải thích gọi AI (tốn chi phí) – chặn bấm liên tục.</summary>
    private async Task KiemTraTanSuatAsync(string maHoSo, CancellationToken ct)
    {
        var moc = DateTime.UtcNow.AddSeconds(-GioiHanChat.SoGiayGiuaHaiLanGiaiThich);
        if (await db.KetQuaGoiYLich.AnyAsync(k => k.MaHoSo == maHoSo && k.NgayTao > moc, ct))
            throw new TooManyRequestsException("Vừa có kết quả giải thích cho hồ sơ này. Vui lòng xem lịch sử hoặc thử lại sau ít giây.");
    }
}
