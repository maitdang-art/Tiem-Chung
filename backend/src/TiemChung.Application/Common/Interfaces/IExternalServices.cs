namespace TiemChung.Application.Common.Interfaces;

// Dịch vụ bên ngoài: tầng nghiệp vụ chỉ biết interface, cài đặt nằm ở TiemChung.Infrastructure.

public interface IPasswordHasher
{
    string Hash(string matKhau);
    bool Verify(string matKhau, string matKhauDaBam);
}

public record AccessToken(string Token, DateTime HetHan);

public interface ITokenService
{
    AccessToken TaoAccessToken(string maTaiKhoan, string hoTen, string vaiTro, string? maCoSo);
}

/// <summary>Gửi một email qua SMTP. Nghiệp vụ không gọi trực tiếp: xếp vào hàng đợi bằng IHangDoiEmailService.</summary>
public interface IEmailSender
{
    /// <summary>Đã cấu hình SMTP chưa; chưa thì GuiAsync chỉ ghi nội dung ra log.</summary>
    bool DaCauHinh { get; }

    Task GuiAsync(string den, string tieuDe, string noiDung, CancellationToken ct = default);
}

/// <summary>Tín hiệu "có email mới trong hàng đợi" để tác vụ gửi email chạy ngay, không chờ hết chu kỳ quét.</summary>
public interface ITinHieuGuiEmail
{
    void BaoCoEmailMoi();

    /// <summary>Chờ tới khi có tín hiệu hoặc hết <paramref name="toiDa"/>.</summary>
    Task ChoAsync(TimeSpan toiDa, CancellationToken ct);
}

/// <summary>Đẩy sự kiện thời gian thực tới trình duyệt qua SignalR (hub /hubs/app).</summary>
public interface IRealtimeNotifier
{
    Task GuiChoTaiKhoanAsync(string maTaiKhoan, string suKien, object duLieu);
    Task GuiChoNhomAsync(string nhom, string suKien, object duLieu);
}

/// <summary>Tên nhóm SignalR dùng chung.</summary>
public static class NhomRealtime
{
    public static string TaiKhoan(string ma) => $"tk:{ma}";
    public static string CuocTroChuyen(string ma) => $"chat:{ma}";
    /// <summary>Nhân viên tư vấn (lễ tân) – nhận yêu cầu "Gặp nhân viên".</summary>
    public const string NhanVienTuVan = "nhan-vien-tu-van";
}

/// <summary>Lưu file người dùng tải lên (ảnh vaccine, tài liệu AI…).</summary>
public interface IFileStorage
{
    /// <summary>Trả về đường dẫn tương đối để lưu vào CSDL, ví dụ "uploads/tai-lieu/abc.txt".</summary>
    Task<string> LuuAsync(string thuMuc, string tenTep, Stream noiDung, CancellationToken ct = default);
    Task<string?> DocVanBanAsync(string duongDan, CancellationToken ct = default);
    void Xoa(string duongDan);
}
