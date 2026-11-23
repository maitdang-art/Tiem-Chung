using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiKhoan.Requests;
using TiemChung.Application.Dtos.TaiKhoan.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Quản trị viên quản lý tài khoản: tạo nhân viên, phân quyền, khóa/mở khóa, đặt lại mật khẩu.</summary>
public interface IQuanLyTaiKhoanService
{
    Task<BasePaginationResponse<TaiKhoanResponse>> LayDanhSachAsync(TaiKhoanQuery query, CancellationToken ct = default);
    Task<TaiKhoanResponse> LayAsync(string maTaiKhoan, CancellationToken ct = default);

    /// <summary>Tạo tài khoản nhân viên/quản trị đã kích hoạt; nhân viên bắt buộc gắn cơ sở y tế.</summary>
    Task<string> TaoAsync(TaoTaiKhoanRequest request, CancellationToken ct = default);

    /// <summary>Cập nhật thông tin và phân quyền; đổi vai trò/cơ sở thì buộc đăng nhập lại.</summary>
    Task CapNhatAsync(string maTaiKhoan, CapNhatTaiKhoanRequest request, CancellationToken ct = default);

    /// <summary>Khóa tài khoản và hủy mọi phiên đăng nhập (refresh token).</summary>
    Task KhoaAsync(string maTaiKhoan, CancellationToken ct = default);

    Task MoKhoaAsync(string maTaiKhoan, CancellationToken ct = default);

    /// <summary>Đặt mật khẩu mới và hủy mọi phiên đăng nhập.</summary>
    Task DatLaiMatKhauAsync(string maTaiKhoan, DatLaiMatKhauTaiKhoanRequest request, CancellationToken ct = default);
}
