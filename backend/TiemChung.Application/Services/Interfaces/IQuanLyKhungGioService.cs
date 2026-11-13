using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.DanhMuc.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Quản trị viên mở khung giờ tiêm dịch vụ cho từng cơ sở.</summary>
public interface IQuanLyKhungGioService
{
    Task<List<KhungGioResponse>> LayDanhSachAsync(KhungGioQuery query, CancellationToken ct = default);

    /// <summary>Tạo một khung giờ; báo 409 nếu chồng lên khung đã có trong ngày.</summary>
    Task<string> TaoAsync(TaoKhungGioRequest request, CancellationToken ct = default);

    /// <summary>Sinh khung giờ hàng loạt cho khoảng ngày; khung chồng lên khung đã có (hoặc đã qua giờ) được bỏ qua.</summary>
    Task<SinhKhungGioResponse> SinhHangLoatAsync(SinhKhungGioRequest request, CancellationToken ct = default);

    /// <summary>Đổi sức chứa – không được nhỏ hơn số người đã đặt.</summary>
    Task CapNhatAsync(string maKhungGio, CapNhatKhungGioRequest request, CancellationToken ct = default);

    /// <summary>Chỉ xóa được khung giờ chưa có ai đặt.</summary>
    Task XoaAsync(string maKhungGio, CancellationToken ct = default);
}
