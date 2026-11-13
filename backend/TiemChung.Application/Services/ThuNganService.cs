using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class ThuNganService(IAppDbContext db, ICurrentUser currentUser) : IThuNganService
{
    public async Task<string> ThuTienAsync(string maPhieu, ThuTienRequest request, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy.Include(p => p.DsChiTietPhieuDangKy)
            .TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (!phieu.LaDichVu()) throw new ConflictException("Phiếu tiêm chủng mở rộng được miễn phí, không cần thu tiền.");
        if (phieu.TrangThaiThanhToan != TrangThaiThanhToanPhieu.ChuaThanhToan) throw new ConflictException("Phiếu đã được thanh toán.");
        if (!QuyTrinhTaiCoSo.PhieuDuocThuTien.Contains(phieu.TrangThai))
            throw new ConflictException("Chỉ thu tiền tại quầy khi khách đã check-in và chưa tiêm xong.");

        // Mũi bác sĩ đã tạm hoãn / chống chỉ định thì không thu
        var soTien = phieu.DsChiTietPhieuDangKy
            .Where(c => !QuyTrinhTaiCoSo.ChiTietKhongTinhTien.Contains(c.TrangThai))
            .Sum(c => c.DonGia);
        if (soTien <= 0) throw new ConflictException("Phiếu không còn mũi nào cần thanh toán.");

        var thanhToan = new ThanhToan
        {
            MaPhieu = phieu.MaPhieu, MaNguoiThu = currentUser.Id, PhuongThuc = request.PhuongThuc, SoTien = soTien,
            MaGiaoDich = string.IsNullOrWhiteSpace(request.MaGiaoDich) ? null : request.MaGiaoDich.Trim(),
            TrangThai = TrangThaiThanhToan.ThanhCong, NgayThanhToan = DateTime.UtcNow,
        };
        db.ThanhToan.Add(thanhToan);
        phieu.TrangThaiThanhToan = TrangThaiThanhToanPhieu.DaThanhToan;
        phieu.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return thanhToan.MaThanhToan;
    }

    public async Task<HoaDonResponse> LapHoaDonAsync(string maPhieu, LapHoaDonRequest request, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy.Include(p => p.DsChiTietPhieuDangKy)
            .TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (!phieu.LaDichVu()) throw new ConflictException("Chỉ lập hóa đơn cho phiếu tiêm dịch vụ.");
        if (phieu.TrangThai != TrangThaiPhieu.HoanThanh) throw new ConflictException("Chỉ lập hóa đơn khi phiếu đã tiêm xong.");
        if (await db.HoaDon.AnyAsync(h => h.MaPhieu == maPhieu, ct)) throw new ConflictException("Phiếu này đã có hóa đơn.");

        var tongThanhToan = phieu.DsChiTietPhieuDangKy.Where(c => c.TrangThai == TrangThaiChiTiet.DaTiem).Sum(c => c.DonGia);
        if (tongThanhToan <= 0) throw new ConflictException("Phiếu không có mũi đã tiêm nào để lập hóa đơn.");

        var (truocThue, tienThue) = ThueHoaDon.TachThue(tongThanhToan, request.ThueSuat);
        db.HoaDon.Add(new HoaDon
        {
            MaPhieu = maPhieu, MaNguoiLap = currentUser.Id, 
            TongTienTruocThue = truocThue, ThueSuat = request.ThueSuat, TienThue = tienThue, TongThanhToan = tongThanhToan,
            NgayLap = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);
        return await LayHoaDonAsync(maPhieu, ct);
    }

    public async Task<HoaDonResponse> LayHoaDonAsync(string maPhieu, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        return await db.HoaDon.Where(h => h.MaPhieu == maPhieu && h.Phieu.MaCoSo == coSo)
                   .Select(h => new HoaDonResponse(
                       h.MaHoaDon, h.SoHoaDon, h.NgayLap, h.NguoiLap.HoTen,
                       h.Phieu.SoDon, h.Phieu.CoSo.TenCoSo, h.Phieu.CoSo.DiaChi, h.Phieu.CoSo.SoDienThoai,
                       h.Phieu.TaiKhoan != null ? h.Phieu.TaiKhoan.HoTen : h.Phieu.HoSo.HoTenNguoiLienHe ?? h.Phieu.HoSo.HoTen,
                       h.Phieu.TaiKhoan != null ? h.Phieu.TaiKhoan.SoDienThoai : h.Phieu.HoSo.SdtNguoiLienHe ?? "",
                       h.Phieu.HoSo.HoTen,
                       h.Phieu.DsChiTietPhieuDangKy.Where(c => c.TrangThai == TrangThaiChiTiet.DaTiem)
                           .OrderBy(c => c.Vaccine.TenVaccine)
                           .Select(c => new ChiTietPhieuResponse(c.MaChiTiet, c.MaVaccine, c.Vaccine.TenVaccine, c.MuiThu, c.DonGia, c.TrangThai))
                           .ToList(),
                       h.TongTienTruocThue, h.ThueSuat, h.TienThue, h.TongThanhToan,
                       h.Phieu.DsThanhToan.Where(t => t.TrangThai != TrangThaiThanhToan.ThatBai && t.TrangThai != TrangThaiThanhToan.DangXuLy)
                           .OrderByDescending(t => t.NgayThanhToan).Select(t => t.PhuongThuc).FirstOrDefault()))
                   .FirstOrDefaultAsync(ct)
               ?? throw new NotFoundException("Phiếu chưa được lập hóa đơn.");
    }
}
