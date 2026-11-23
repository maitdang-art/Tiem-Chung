namespace TiemChung.Infrastructure.Payments;

public class VnPayOptions
{
    public const string Section = "VnPay";

    /// <summary>Mã website (vnp_TmnCode) VNPay cấp khi đăng ký sandbox/merchant.</summary>
    public string TmnCode { get; set; } = "";
    /// <summary>Khóa bí mật ký HMAC-SHA512. Đặt bằng user-secrets/biến môi trường, không commit.</summary>
    public string HashSecret { get; set; } = "";
    public string PaymentUrl { get; set; } = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
    /// <summary>Trang kết quả thanh toán của frontend – VNPay chuyển người dùng về đây kèm tham số vnp_*.</summary>
    public string ReturnUrl { get; set; } = "http://localhost:5173/thanh-toan/ket-qua";
    /// <summary>Thời hạn của link thanh toán.</summary>
    public int SoPhutHetHan { get; set; } = 15;

    public bool DaCauHinh => !string.IsNullOrEmpty(TmnCode) && !string.IsNullOrEmpty(HashSecret);
}
