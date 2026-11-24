using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.ThongBaoNhacLich;

/// <summary>
/// Hàng đợi email (mẫu transactional outbox, bảng NhatKyEmail): nghiệp vụ chỉ xếp email vào bảng trong cùng lần lưu
/// với dữ liệu của mình, tác vụ nền mới gửi qua SMTP, lỗi thì thử lại và ghi nhật ký.
/// </summary>
public interface IHangDoiEmailService
{
    /// <summary>
    /// Thêm email vào hàng đợi (chưa lưu): người gọi tự <c>SaveChangesAsync</c> cùng dữ liệu nghiệp vụ, rồi gọi <see cref="DanhThuc"/>.
    /// </summary>
    /// <param name="thongBao">Thông báo mà email gửi kèm (null với email không gắn thông báo, ví dụ OTP).</param>
    void Them(string nguoiNhan, string tieuDe, string noiDung, string loaiEmail, ThongBao? thongBao = null);

    /// <summary>Báo tác vụ gửi email chạy ngay (gọi sau khi đã lưu).</summary>
    void DanhThuc();

    /// <summary>Tác vụ nền: gửi một lô email đến lượt. Trả số email đã xử lý trong lô.</summary>
    Task<int> GuiLoAsync(CancellationToken ct = default);
}
