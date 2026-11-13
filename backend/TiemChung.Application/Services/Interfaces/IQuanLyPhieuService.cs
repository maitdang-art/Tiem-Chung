using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.QuanLyPhieu;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Quản trị viên theo dõi toàn bộ phiếu đăng ký (mọi cơ sở), thanh toán, hoàn tiền và hủy phiếu khi cần.</summary>
public interface IQuanLyPhieuService
{
    Task<BasePaginationResponse<PhieuQuanTriResponse>> LayDanhSachAsync(QuanLyPhieuQuery query, CancellationToken ct = default);
    Task<PhieuQuanTriChiTietResponse> LayChiTietAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>
    /// Hủy phiếu chưa kết thúc: hủy các mũi chưa tiêm, trả chỗ khung giờ, ghi nhận hoàn phần tiền chưa tiêm, báo người dân.
    /// </summary>
    Task HuyAsync(string maPhieu, HuyPhieuQuanTriRequest request, CancellationToken ct = default);
}
