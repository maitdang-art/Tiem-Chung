using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Dtos.QuanLyPhieu;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.TaiCoSo;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services.DatLich;

public class QuanLyPhieuService(IAppDbContext db, IThongBaoService thongBaoService) : IQuanLyPhieuService
{
    /// <summary>Phiếu đã kết thúc thì không hủy được nữa.</summary>
    private static readonly string[] DaKetThuc = [TrangThaiPhieu.HoanThanh, TrangThaiPhieu.DaHuy, TrangThaiPhieu.QuaHan, TrangThaiPhieu.TamHoan];

    public Task<BasePaginationResponse<PhieuQuanTriResponse>> LayDanhSachAsync(QuanLyPhieuQuery query, CancellationToken ct = default)
    {
        var q = db.PhieuDangKy.LocTuKhoa(query.Filter);
        if (query.MaCoSo is { } coSo) q = q.Where(p => p.MaCoSo == coSo);
        if (!string.IsNullOrWhiteSpace(query.TrangThai)) q = q.Where(p => p.TrangThai == query.TrangThai);
        if (!string.IsNullOrWhiteSpace(query.TrangThaiThanhToan)) q = q.Where(p => p.TrangThaiThanhToan == query.TrangThaiThanhToan);
        if (query.LoaiPhieu == LoaiChuongTrinh.DichVu) q = q.Where(p => p.MaKhungGio != null);
        if (query.LoaiPhieu == LoaiChuongTrinh.Tcmr) q = q.Where(p => p.MaDot != null);
        if (query.TuNgay is { } tu) q = q.Where(p => (p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau) >= tu);
        if (query.DenNgay is { } den) q = q.Where(p => (p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau) <= den);

        return q.OrderByDescending(p => p.NgayTao)
            .Select(p => new PhieuQuanTriResponse(
                p.MaPhieu, p.SoDon, p.MaKhungGio != null ? LoaiChuongTrinh.DichVu : LoaiChuongTrinh.Tcmr,
                p.HoSo.HoTen, p.TaiKhoan != null ? p.TaiKhoan.HoTen : p.HoSo.HoTenNguoiLienHe ?? "", p.TaiKhoan != null ? p.TaiKhoan.SoDienThoai : p.HoSo.SdtNguoiLienHe ?? "", p.CoSo.TenCoSo,
                p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau,
                p.TongTien,
                p.DsThanhToan.Where(t => t.TrangThai == TrangThaiThanhToan.ThanhCong || t.TrangThai == TrangThaiThanhToan.DaHoanTien)
                    .Sum(t => t.SoTien),
                p.DsThanhToan.Sum(t => t.SoTienHoan ?? 0),
                p.TrangThai, p.TrangThaiThanhToan, p.NgayTao))
            .ToPageAsync(query, ct);
    }

    public async Task<PhieuQuanTriChiTietResponse> LayChiTietAsync(string maPhieu, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu).Select(PhieuTaiCoSo.ToResponse(db)).FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký.");
        var tenCoSo = await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu).Select(p => p.CoSo.TenCoSo).FirstAsync(ct);
        var dsThanhToan = await db.ThanhToan.Where(t => t.MaPhieu == maPhieu).OrderBy(t => t.NgayThanhToan)
            .Select(t => new ThanhToanResponse(t.MaThanhToan, t.PhuongThuc, t.SoTien, t.MaGiaoDich, t.TrangThai, t.SoTienHoan, t.NgayThanhToan))
            .ToListAsync(ct);
        return new PhieuQuanTriChiTietResponse(phieu, tenCoSo, dsThanhToan);
    }

    public async Task HuyAsync(string maPhieu, HuyPhieuQuanTriRequest request, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy
                        .Include(p => p.HoSo).Include(p => p.DsChiTietPhieuDangKy).Include(p => p.DsThanhToan)
                        .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu, ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký.");
        if (DaKetThuc.Contains(phieu.TrangThai)) throw new ConflictException("Phiếu đã kết thúc nên không thể hủy.");
        if (phieu.DsChiTietPhieuDangKy.Any(c => c.TrangThai == TrangThaiChiTiet.DaTiem))
            throw new ConflictException("Phiếu đã có mũi được tiêm nên không thể hủy. Hãy hủy từng mũi chưa tiêm tại phòng tiêm.");

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        phieu.TrangThai = TrangThaiPhieu.DaHuy;
        phieu.LyDo = request.LyDo.Trim();
        phieu.NgayCapNhat = DateTime.UtcNow;
        foreach (var c in phieu.DsChiTietPhieuDangKy.Where(c => c.TrangThai != TrangThaiChiTiet.DaTiem))
            c.TrangThai = TrangThaiChiTiet.DaHuy;
        var soTienHoan = PhieuTaiCoSo.HoanTienPhanChuaTiem(phieu);
        // Trả lại chỗ khung giờ; phiếu TCMR không giữ chỗ riêng (sức chứa đợt tính từ số phiếu còn hiệu lực)
        if (phieu.MaKhungGio is { } maKhungGio)
            await db.KhungGio.Where(k => k.MaKhungGio == maKhungGio && k.SoLuongDaDat > 0)
                .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat - 1), ct);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await thongBaoService.TaoAsync(new TaoThongBaoRequest(
            phieu.MaTaiKhoan, "Phiếu đăng ký đã bị hủy",
            $"Phiếu {phieu.SoDon} tiêm cho {phieu.HoSo.HoTen} đã được cơ sở hủy. Lý do: {phieu.LyDo.TrimEnd('.')}."
            + PhieuTaiCoSo.CauHoanTien(soTienHoan),
            LoaiThongBao.HeThong, phieu.MaPhieu), ct);
    }
}
