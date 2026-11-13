using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Lễ tân: hàng chờ phiếu của cơ sở, duyệt / từ chối phiếu, check-in khi người tiêm đến.</summary>
public interface ITiepNhanService
{
    Task<BasePaginationResponse<PhieuTaiCoSoResponse>> DanhSachAsync(PhieuTaiCoSoQuery query, CancellationToken ct = default);

    /// <summary>Số phiếu theo từng trạng thái (cùng bộ lọc ngày + từ khóa) để hiện trên các tab.</summary>
    Task<Dictionary<string, int>> DemTheoTrangThaiAsync(DateOnly? ngay, string? tuKhoa, CancellationToken ct = default);

    Task<PhieuTaiCoSoResponse> LayAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>CHO_DUYET → DA_DUYET, báo kết quả cho người đặt.</summary>
    Task DuyetAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>→ TU_CHOI: trả chỗ khung giờ, ghi nhận hoàn tiền đã thanh toán trực tuyến, báo người đặt.</summary>
    Task TuChoiAsync(string maPhieu, TuChoiPhieuRequest request, CancellationToken ct = default);

    /// <summary>Phiếu dịch vụ chờ duyệt → YEU_CAU_BO_SUNG kèm nội dung cần bổ sung; người dân đổi lịch xong phiếu về chờ duyệt.</summary>
    Task YeuCauBoSungAsync(string maPhieu, TuChoiPhieuRequest request, CancellationToken ct = default);

    /// <summary>Người tiêm đến cơ sở đúng ngày hẹn: DA_DUYET (hoặc CHO_DUYET – tự duyệt) → CHO_KHAM.</summary>
    Task CheckInAsync(string maPhieu, CancellationToken ct = default);
}
