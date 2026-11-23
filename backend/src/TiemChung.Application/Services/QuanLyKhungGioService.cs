using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.DanhMuc.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class QuanLyKhungGioService(IAppDbContext db) : IQuanLyKhungGioService
{
    public async Task<List<KhungGioResponse>> LayDanhSachAsync(KhungGioQuery query, CancellationToken ct = default)
    {
        var tuNgay = query.TuNgay ?? GioVietNam.Today;
        var denNgay = query.DenNgay ?? tuNgay.AddDays(6);
        KiemTraKhoangNgay(tuNgay, denNgay);
        return await db.KhungGio.Where(k => k.MaCoSo == query.MaCoSo && k.Ngay >= tuNgay && k.Ngay <= denNgay)
            .OrderBy(k => k.Ngay).ThenBy(k => k.GioBatDau)
            .Select(ToResponse)
            .ToListAsync(ct);
    }

    public async Task<string> TaoAsync(TaoKhungGioRequest request, CancellationToken ct = default)
    {
        await KiemTraCoSoAsync(request.MaCoSo, ct);
        if (request.GioKetThuc <= request.GioBatDau) throw new BadRequestException("Giờ kết thúc phải sau giờ bắt đầu.");
        if (DaQua(request.Ngay, request.GioBatDau)) throw new BadRequestException("Không thể tạo khung giờ đã qua.");
        if (await db.KhungGio.AnyAsync(k => k.MaCoSo == request.MaCoSo && k.Ngay == request.Ngay
                                            && k.GioBatDau < request.GioKetThuc && k.GioKetThuc > request.GioBatDau, ct))
            throw new ConflictException("Khung giờ bị trùng với khung giờ đã có trong ngày.");

        var khungGio = new KhungGio
        {
            MaCoSo = request.MaCoSo, Ngay = request.Ngay, GioBatDau = request.GioBatDau, GioKetThuc = request.GioKetThuc,
            SoLuongToiDa = request.SoLuongToiDa, SoLuongDaDat = 0,
        };
        db.KhungGio.Add(khungGio);
        await db.SaveChangesAsync(ct);
        return khungGio.MaKhungGio;
    }

    public async Task<SinhKhungGioResponse> SinhHangLoatAsync(SinhKhungGioRequest request, CancellationToken ct = default)
    {
        await KiemTraCoSoAsync(request.MaCoSo, ct);
        if (request.TuNgay < GioVietNam.Today) throw new BadRequestException("Không thể tạo khung giờ cho ngày đã qua.");
        KiemTraKhoangNgay(request.TuNgay, request.DenNgay);
        if (request.DsThu?.Any(t => t is < 0 or > 6) == true) throw new BadRequestException("Thứ trong tuần không hợp lệ.");
        var dsKhung = TaoDsKhung(request.DsGioBatDau, request.ThoiLuongPhut);
        var dsThu = request.DsThu is { Count: > 0 } ? request.DsThu.ToHashSet() : null;

        var daCo = await db.KhungGio
            .Where(k => k.MaCoSo == request.MaCoSo && k.Ngay >= request.TuNgay && k.Ngay <= request.DenNgay)
            .Select(k => new { k.Ngay, k.GioBatDau, k.GioKetThuc })
            .ToListAsync(ct);

        int soDaTao = 0, soBoQua = 0;
        for (var ngay = request.TuNgay; ngay <= request.DenNgay; ngay = ngay.AddDays(1))
        {
            if (dsThu != null && !dsThu.Contains((int)ngay.DayOfWeek)) continue;
            foreach (var (batDau, ketThuc) in dsKhung)
            {
                if (DaQua(ngay, batDau) || daCo.Any(k => k.Ngay == ngay && k.GioBatDau < ketThuc && k.GioKetThuc > batDau))
                {
                    soBoQua++;
                    continue;
                }
                db.KhungGio.Add(new KhungGio
                {
                    MaCoSo = request.MaCoSo, Ngay = ngay, GioBatDau = batDau, GioKetThuc = ketThuc,
                    SoLuongToiDa = request.SoLuongToiDa, SoLuongDaDat = 0,
                });
                soDaTao++;
            }
        }
        await db.SaveChangesAsync(ct);
        return new SinhKhungGioResponse(soDaTao, soBoQua);
    }

    public async Task CapNhatAsync(string maKhungGio, CapNhatKhungGioRequest request, CancellationToken ct = default)
    {
        var khungGio = await TimAsync(maKhungGio, ct);
        if (request.SoLuongToiDa < khungGio.SoLuongDaDat)
            throw new BadRequestException($"Đã có {khungGio.SoLuongDaDat} lượt đặt, sức chứa không được nhỏ hơn số này.");
        khungGio.SoLuongToiDa = request.SoLuongToiDa;
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maKhungGio, CancellationToken ct = default)
    {
        var khungGio = await TimAsync(maKhungGio, ct);
        if (khungGio.SoLuongDaDat > 0 || await db.PhieuDangKy.AnyAsync(p => p.MaKhungGio == maKhungGio, ct))
            throw new ConflictException("Khung giờ đã có người đặt nên không thể xóa.");
        db.KhungGio.Remove(khungGio);
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Hỗ trợ ----------------

    private async Task<KhungGio> TimAsync(string maKhungGio, CancellationToken ct) =>
        await db.KhungGio.FirstOrDefaultAsync(k => k.MaKhungGio == maKhungGio, ct)
        ?? throw new NotFoundException("Không tìm thấy khung giờ.");

    private async Task KiemTraCoSoAsync(string maCoSo, CancellationToken ct)
    {
        var dangHoatDong = await db.CoSoYTe.Where(c => c.MaCoSo == maCoSo).Select(c => (bool?)c.TrangThai).FirstOrDefaultAsync(ct)
                           ?? throw new BadRequestException("Cơ sở y tế không tồn tại.");
        if (!dangHoatDong) throw new BadRequestException("Cơ sở y tế đang ngừng hoạt động.");
    }

    private static void KiemTraKhoangNgay(DateOnly tuNgay, DateOnly denNgay)
    {
        if (denNgay < tuNgay) throw new BadRequestException("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
        if (denNgay.DayNumber - tuNgay.DayNumber >= GioiHanQuanTri.SoNgayKhungGioToiDa)
            throw new BadRequestException($"Chỉ thao tác tối đa {GioiHanQuanTri.SoNgayKhungGioToiDa} ngày mỗi lần.");
    }

    private static bool DaQua(DateOnly ngay, TimeOnly gioBatDau) => ngay.ToDateTime(gioBatDau) <= GioVietNam.Now;

    /// <summary>Các cặp (bắt đầu, kết thúc) trong một ngày, đã sắp xếp; báo lỗi nếu qua nửa đêm hoặc chồng lên nhau.</summary>
    private static List<(TimeOnly BatDau, TimeOnly KetThuc)> TaoDsKhung(IEnumerable<TimeOnly> dsGioBatDau, int thoiLuongPhut)
    {
        var dsKhung = dsGioBatDau.Distinct().Order()
            .Select(g => (BatDau: g, KetThuc: g.AddMinutes(thoiLuongPhut)))
            .ToList();
        if (dsKhung.Any(k => k.KetThuc <= k.BatDau)) throw new BadRequestException("Khung giờ không được kéo dài qua nửa đêm.");
        for (var i = 1; i < dsKhung.Count; i++)
            if (dsKhung[i].BatDau < dsKhung[i - 1].KetThuc)
                throw new BadRequestException("Các khung giờ bị chồng lên nhau, hãy giảm thời lượng hoặc đổi giờ bắt đầu.");
        return dsKhung;
    }

    private static readonly Expression<Func<KhungGio, KhungGioResponse>> ToResponse = k => new KhungGioResponse(
        k.MaKhungGio, k.MaCoSo, k.Ngay, k.GioBatDau, k.GioKetThuc, k.SoLuongToiDa, k.SoLuongDaDat);
}
