using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Quản trị đợt tiêm chủng mở rộng: lịch cố định tại trạm y tế, vắc xin được cấp, trạng thái đợt.</summary>
public interface IDotTiemService
{
    Task<BasePaginationResponse<DotTiemResponse>> LayDanhSachAsync(DotTiemQuery query, CancellationToken ct = default);
    Task<DotTiemResponse> LayAsync(string maDot, CancellationToken ct = default);

    /// <summary>Cơ sở y tế đang hoạt động (lựa chọn khi tạo đợt).</summary>
    Task<List<CoSoLuaChonResponse>> LayCoSoAsync(CancellationToken ct = default);

    Task<string> TaoAsync(LuuDotTiemRequest request, CancellationToken ct = default);
    Task CapNhatAsync(string maDot, LuuDotTiemRequest request, CancellationToken ct = default);

    /// <summary>Chỉ xóa được đợt chưa có người đăng ký và chưa gửi lời mời; còn lại phải hủy đợt.</summary>
    Task XoaAsync(string maDot, CancellationToken ct = default);

    /// <summary>
    /// Chuyển trạng thái theo <see cref="Domain.Constants.TcmrConstants.ChuyenTrangThaiDot"/>.
    /// Hủy đợt thì hủy mọi phiếu chưa tiêm xong; hủy/tạm dừng/tiếp tục đều báo cho người đã đăng ký.
    /// </summary>
    Task DoiTrangThaiAsync(string maDot, DoiTrangThaiDotRequest request, CancellationToken ct = default);

    Task<BasePaginationResponse<DangKyDotResponse>> LayDangKyAsync(string maDot, DangKyDotQuery query, CancellationToken ct = default);
}
