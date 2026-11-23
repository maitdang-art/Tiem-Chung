using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class ThanhToanOnlineService(
    IAppDbContext db, ICurrentUser currentUser, IPaymentGateway gateway, ILogger<ThanhToanOnlineService> logger)
    : IThanhToanOnlineService
{
    private enum KetQuaXuLy { DaGhiNhan, DaXuLyTruoc, SaiChuKy, KhongTimThay, SaiSoTien }

    public async Task<TaoThanhToanResponse> TaoAsync(string maPhieu, string diaChiIp, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var phieu = await db.PhieuDangKy.AsNoTracking().FirstOrDefaultAsync(p => p.MaPhieu == maPhieu && p.MaTaiKhoan == ma, ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký.");
        if (!DieuKienDatLich.DuocThanhToanOnline(phieu.MaKhungGio != null, phieu.TrangThai, phieu.TrangThaiThanhToan, phieu.TongTien))
            throw new ConflictException(phieu.TrangThaiThanhToan == TrangThaiThanhToanPhieu.DaThanhToan
                ? "Phiếu đã được thanh toán."
                : "Phiếu không ở trạng thái có thể thanh toán trực tuyến.");

        // Lần thanh toán trước bị bỏ dở (đóng trang, quay lại) thì coi như thất bại; xem XuLyKetQuaAsync nếu nó vẫn về sau
        await db.ThanhToan.Where(t => t.MaPhieu == maPhieu && t.TrangThai == TrangThaiThanhToan.DangXuLy)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.TrangThai, TrangThaiThanhToan.ThatBai), ct);

        var thanhToan = new ThanhToan
        {
            MaPhieu = maPhieu, PhuongThuc = PhuongThucThanhToan.VnPay, SoTien = phieu.TongTien,
            TrangThai = TrangThaiThanhToan.DangXuLy, NgayThanhToan = DateTime.UtcNow,
        };
        db.ThanhToan.Add(thanhToan);
        await db.SaveChangesAsync(ct);

        // Cổng thanh toán khuyến nghị nội dung không dấu
        var url = gateway.TaoUrlThanhToan(new YeuCauThanhToanOnline(
            thanhToan.MaThanhToan, thanhToan.SoTien, $"Thanh toan phieu tiem chung {phieu.SoDon}", diaChiIp));
        return new TaoThanhToanResponse(thanhToan.MaThanhToan, url, gateway.TenCong);
    }

    public async Task<KetQuaThanhToanResponse> XacNhanAsync(IReadOnlyDictionary<string, string> thamSo, CancellationToken ct = default)
    {
        var (ketQua, maThanhToan) = await XuLyKetQuaAsync(thamSo, ct);
        return ketQua switch
        {
            KetQuaXuLy.SaiChuKy => throw new BadRequestException("Dữ liệu thanh toán không hợp lệ (sai chữ ký)."),
            KetQuaXuLy.KhongTimThay => throw new NotFoundException("Không tìm thấy giao dịch thanh toán."),
            KetQuaXuLy.SaiSoTien => throw new BadRequestException("Số tiền thanh toán không khớp với giao dịch."),
            _ => await db.ThanhToan.Where(t => t.MaThanhToan == maThanhToan)
                .Select(t => new KetQuaThanhToanResponse(
                    t.MaThanhToan, t.MaPhieu, t.Phieu.SoDon, t.TrangThai, t.SoTien, t.MaGiaoDich, t.NgayThanhToan))
                .FirstAsync(ct),
        };
    }

    public async Task<VnPayIpnResponse> XuLyIpnAsync(IReadOnlyDictionary<string, string> thamSo, CancellationToken ct = default)
    {
        try
        {
            var (ketQua, _) = await XuLyKetQuaAsync(thamSo, ct);
            return ketQua switch
            {
                KetQuaXuLy.DaGhiNhan => VnPayIpnResponse.ThanhCong,
                KetQuaXuLy.DaXuLyTruoc => VnPayIpnResponse.DaXacNhan,
                KetQuaXuLy.SaiChuKy => VnPayIpnResponse.SaiChuKy,
                KetQuaXuLy.KhongTimThay => VnPayIpnResponse.KhongTimThay,
                _ => VnPayIpnResponse.SaiSoTien,
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Lỗi xử lý IPN thanh toán");
            return VnPayIpnResponse.LoiKhac;
        }
    }

    // ---------------- Hỗ trợ ----------------

    /// <summary>Kiểm tra chữ ký, đối chiếu giao dịch rồi ghi kết quả đúng một lần (return URL và IPN có thể cùng về).</summary>
    private async Task<(KetQuaXuLy KetQua, string MaThanhToan)> XuLyKetQuaAsync(
        IReadOnlyDictionary<string, string> thamSo, CancellationToken ct)
    {
        var ketQua = gateway.DocKetQua(thamSo);
        if (!ketQua.ChuKyHopLe) return (KetQuaXuLy.SaiChuKy, default);
        var maThanhToan = ketQua.MaThamChieu;
        if (string.IsNullOrWhiteSpace(maThanhToan)) return (KetQuaXuLy.KhongTimThay, default);

        var thanhToan = await db.ThanhToan.Where(t => t.MaThanhToan == maThanhToan)
            .Select(t => new { t.MaPhieu, t.SoTien })
            .FirstOrDefaultAsync(ct);
        if (thanhToan is null) return (KetQuaXuLy.KhongTimThay, maThanhToan);
        if (thanhToan.SoTien != ketQua.SoTien) return (KetQuaXuLy.SaiSoTien, maThanhToan);

        var bayGio = DateTime.UtcNow;
        var trangThaiMoi = ketQua.ThanhCong ? TrangThaiThanhToan.ThanhCong : TrangThaiThanhToan.ThatBai;
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // UPDATE có điều kiện = khóa idempotent: chỉ giao dịch còn chờ (hoặc bị bỏ dở, chưa có mã giao dịch) mới được ghi
        var daGhi = await db.ThanhToan
            .Where(t => t.MaThanhToan == maThanhToan
                        && (t.TrangThai == TrangThaiThanhToan.DangXuLy
                            || (t.TrangThai == TrangThaiThanhToan.ThatBai && t.MaGiaoDich == null)))
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.TrangThai, trangThaiMoi)
                .SetProperty(t => t.MaGiaoDich, ketQua.MaGiaoDich)
                .SetProperty(t => t.NgayThanhToan, bayGio), ct);
        if (daGhi == 0) return (KetQuaXuLy.DaXuLyTruoc, maThanhToan);

        if (ketQua.ThanhCong) await GhiNhanDaThanhToanAsync(thanhToan.MaPhieu, maThanhToan, bayGio, ct);
        await tx.CommitAsync(ct);
        return (KetQuaXuLy.DaGhiNhan, maThanhToan);
    }

    /// <summary>
    /// Phiếu chuyển DA_THANH_TOAN. Nếu tiền về khi phiếu không còn được thanh toán (đã hủy, quá hạn, tạm hoãn, đã tiêm xong…)
    /// hoặc đã được thanh toán bằng giao dịch khác thì ghi nhận giao dịch này cần hoàn tiền.
    /// </summary>
    private async Task GhiNhanDaThanhToanAsync(string maPhieu, string maThanhToan, DateTime bayGio, CancellationToken ct)
    {
        var capNhatPhieu = await db.PhieuDangKy
            .Where(p => p.MaPhieu == maPhieu && QuyDinhDatLich.PhieuDuocThanhToanOnline.Contains(p.TrangThai)
                        && p.TrangThaiThanhToan == TrangThaiThanhToanPhieu.ChuaThanhToan)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.TrangThaiThanhToan, TrangThaiThanhToanPhieu.DaThanhToan)
                .SetProperty(p => p.NgayCapNhat, bayGio), ct);
        if (capNhatPhieu == 1) return;

        logger.LogWarning("Giao dịch {MaThanhToan} thành công nhưng phiếu {MaPhieu} không còn được thanh toán – ghi nhận hoàn tiền",
            maThanhToan, maPhieu);
        await db.ThanhToan.Where(t => t.MaThanhToan == maThanhToan)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.TrangThai, TrangThaiThanhToan.DaHoanTien)
                .SetProperty(t => t.SoTienHoan, t => (decimal?)t.SoTien), ct);
        await db.PhieuDangKy
            .Where(p => p.MaPhieu == maPhieu && !QuyDinhDatLich.PhieuDuocThanhToanOnline.Contains(p.TrangThai)
                        && p.TrangThaiThanhToan == TrangThaiThanhToanPhieu.ChuaThanhToan)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.TrangThaiThanhToan, TrangThaiThanhToanPhieu.HoanTien), ct);
    }
}
