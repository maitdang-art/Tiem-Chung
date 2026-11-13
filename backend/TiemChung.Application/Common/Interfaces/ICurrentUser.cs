using TiemChung.Application.Common.Exceptions;

namespace TiemChung.Application.Common.Interfaces;

/// <summary>Người đang gọi API (đọc từ JWT).</summary>
public interface ICurrentUser
{
    string? MaTaiKhoan { get; }
    string? VaiTro { get; }
    /// <summary>Cơ sở y tế của nhân viên (null với người dân, quản trị viên).</summary>
    string? MaCoSo { get; }

    /// <summary>Mã tài khoản; báo 401 nếu chưa đăng nhập.</summary>
    string Id => MaTaiKhoan ?? throw new UnauthorizedException("Bạn cần đăng nhập.");

    /// <summary>Cơ sở của nhân viên; báo 403 nếu tài khoản không gắn cơ sở.</summary>
    string CoSoBatBuoc => MaCoSo ?? throw new ForbiddenException("Tài khoản chưa được gán cơ sở y tế.");
}
