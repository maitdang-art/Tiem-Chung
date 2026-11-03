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
    AccessToken TaoAccessToken(Guid maTaiKhoan, string hoTen, string vaiTro, Guid? maCoSo);
}

public interface IEmailSender
{
    Task GuiAsync(string den, string tieuDe, string noiDung, CancellationToken ct = default);
}

/// <summary>Đẩy sự kiện thời gian thực tới trình duyệt qua SignalR (hub /hubs/app).</summary>
public interface IRealtimeNotifier
{
    Task GuiChoTaiKhoanAsync(Guid maTaiKhoan, string suKien, object duLieu);
    Task GuiChoNhomAsync(string nhom, string suKien, object duLieu);
}

/// <summary>Tên nhóm SignalR dùng chung.</summary>
public static class NhomRealtime
{
    public static string TaiKhoan(Guid ma) => $"tk:{ma}";
    public static string CuocTroChuyen(Guid ma) => $"chat:{ma}";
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
