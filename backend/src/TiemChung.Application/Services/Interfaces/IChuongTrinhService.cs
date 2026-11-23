using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Chương trình tiêm chủng (TCMR, dịch vụ) – quản trị viên xem và cập nhật thông tin.</summary>
public interface IChuongTrinhService
{
    Task<List<ChuongTrinhResponse>> LayDanhSachAsync(CancellationToken ct = default);
    Task CapNhatAsync(string maChuongTrinh, CapNhatChuongTrinhRequest request, CancellationToken ct = default);

    /// <summary>Vắc xin thuộc chương trình TCMR (lựa chọn khi lập lịch TCMR và tạo đợt tiêm).</summary>
    Task<List<VaccineTcmrResponse>> LayVaccineTcmrAsync(CancellationToken ct = default);
}
