namespace TiemChung.Application.Options;

public class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "TiemChungDaNang";
    public string Audience { get; set; } = "TiemChungDaNang";
    /// <summary>Khóa ký HMAC, tối thiểu 32 ký tự. Đặt bằng user-secrets/biến môi trường, không commit.</summary>
    public string Secret { get; set; } = "";
    public int AccessTokenPhut { get; set; } = 15;
    /// <summary>Hạn tuyệt đối của refresh token (cột ngayHetHan).</summary>
    public int RefreshTokenNgay { get; set; } = 7;
    /// <summary>Hết hạn nếu không dùng trong khoảng này (cột hetHanKhongHoatDong).</summary>
    public int KhongHoatDongPhut { get; set; } = 120;
}
