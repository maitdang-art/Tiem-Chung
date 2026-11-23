using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.ThongKe;
using TiemChung.Application.Services.Kho;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services.ThongKe;

public class ThongKeService(IAppDbContext db, IQuanLyKhoService khoService) : IThongKeService
{
    public async Task<ThongKeResponse> LayThongKeAsync(ThongKeQuery query, CancellationToken ct = default)
    {
        var denNgay = query.DenNgay ?? GioVietNam.Today;
        var tuNgay = query.TuNgay ?? denNgay.AddDays(1 - GioiHanQuanTri.SoNgayThongKeMacDinh);
        if (denNgay < tuNgay) throw new BadRequestException("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
        var soNgay = denNgay.DayNumber - tuNgay.DayNumber + 1;
        if (soNgay > GioiHanQuanTri.SoNgayThongKeToiDa)
            throw new BadRequestException($"Chỉ thống kê tối đa {GioiHanQuanTri.SoNgayThongKeToiDa} ngày mỗi lần.");

        // Cột TIMESTAMP lưu UTC: đổi khoảng ngày giờ Việt Nam sang [tu, den)
        var tu = GioVietNam.ToUtc(tuNgay, TimeOnly.MinValue);
        var den = GioVietNam.ToUtc(denNgay.AddDays(1), TimeOnly.MinValue);
        var maCoSo = query.MaCoSo;

        // ---- Mũi tiêm (không tính mũi nhập từ sổ cũ) ----
        var muiTiem = db.LichSuTiem.Where(l => l.NgayTiem >= tu && l.NgayTiem < den && l.TrangThai != TrangThaiLichSu.NhapTuSoCu);
        if (maCoSo != null) muiTiem = muiTiem.Where(l => l.MaCoSo == maCoSo);

        var tongMui = await muiTiem.CountAsync(ct);
        var soNguoi = await muiTiem.Select(l => l.MaHoSo).Distinct().CountAsync(ct);
        var demTheoNgay = (await muiTiem
                .GroupBy(l => l.NgayTiem.AddHours(7).Date)
                .Select(g => new { Ngay = g.Key, SoMui = g.Count() })
                .ToListAsync(ct))
            .ToDictionary(x => DateOnly.FromDateTime(x.Ngay), x => x.SoMui);
        var muiTheoNgay = Enumerable.Range(0, soNgay)
            .Select(i => tuNgay.AddDays(i))
            .Select(ngay => new MuiTiemTheoNgay(ngay, demTheoNgay.GetValueOrDefault(ngay)))
            .ToList();
        var topVaccine = await muiTiem
            .GroupBy(l => new { l.MaVaccine, l.Vaccine.TenVaccine })
            .Select(g => new { g.Key, SoMui = g.Count() })
            .OrderByDescending(x => x.SoMui).ThenBy(x => x.Key.TenVaccine)
            .Take(GioiHanQuanTri.SoVaccineTop)
            .Select(x => new TopVaccine(x.Key.MaVaccine, x.Key.TenVaccine, x.SoMui))
            .ToListAsync(ct);
        var muiTheoChuongTrinh = await muiTiem
            .GroupBy(l => l.Vaccine.ChuongTrinh.LoaiChuongTrinh)
            .Select(g => new SoLuongTheoNhom(g.Key, g.Count()))
            .ToListAsync(ct);

        // ---- Phiếu đăng ký tạo trong khoảng ----
        var phieu = db.PhieuDangKy.Where(p => p.NgayTao >= tu && p.NgayTao < den);
        if (maCoSo != null) phieu = phieu.Where(p => p.MaCoSo == maCoSo);
        var phieuTheoTrangThai = await phieu
            .GroupBy(p => p.TrangThai)
            .Select(g => new SoLuongTheoNhom(g.Key, g.Count()))
            .ToListAsync(ct);

        // ---- Doanh thu: tiền thu thành công trừ tiền đã hoàn ----
        var thanhToan = db.ThanhToan.Where(t => t.NgayThanhToan >= tu && t.NgayThanhToan < den
                                                && (t.TrangThai == TrangThaiThanhToan.ThanhCong
                                                    || t.TrangThai == TrangThaiThanhToan.DaHoanTien));
        if (maCoSo != null) thanhToan = thanhToan.Where(t => t.Phieu.MaCoSo == maCoSo);
        var tongThu = await thanhToan.SumAsync(t => t.SoTien, ct);
        var tongHoan = await thanhToan.SumAsync(
            t => t.SoTienHoan ?? (t.TrangThai == TrangThaiThanhToan.DaHoanTien ? t.SoTien : 0), ct);

        // ---- Phản ứng sau tiêm của các mũi trong khoảng ----
        var theoDoi = db.TheoDoiSauTiem.Where(t => t.LichSu.NgayTiem >= tu && t.LichSu.NgayTiem < den);
        if (maCoSo != null) theoDoi = theoDoi.Where(t => t.LichSu.MaCoSo == maCoSo);
        var soCaTheoDoi = await theoDoi.CountAsync(ct);
        var soCaPhanUng = await theoDoi.CountAsync(t => t.CoPhanUng, ct);
        var phanUngTheoMucDo = await theoDoi.Where(t => t.CoPhanUng)
            .GroupBy(t => t.MucDo ?? MucDoPhanUng.ThongThuong)
            .Select(g => new SoLuongTheoNhom(g.Key, g.Count()))
            .ToListAsync(ct);

        var canhBaoKho = await khoService.LayCanhBaoAsync(maCoSo, ct);

        return new ThongKeResponse(
            tuNgay, denNgay, tongMui, soNguoi, phieuTheoTrangThai.Sum(x => x.SoLuong), phieuTheoTrangThai,
            new DoanhThuResponse(tongThu, tongHoan, tongThu - tongHoan), muiTheoNgay, topVaccine, muiTheoChuongTrinh,
            new PhanUngSauTiemResponse(soCaTheoDoi, soCaPhanUng, phanUngTheoMucDo),
            new KhoThongKeResponse(canhBaoKho.DsTonThap.Count, canhBaoKho.SoLoSapHetHan, canhBaoKho.SoLoDaHetHan));
    }
}
