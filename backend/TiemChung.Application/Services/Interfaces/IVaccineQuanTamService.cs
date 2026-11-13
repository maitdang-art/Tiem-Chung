using TiemChung.Application.Dtos.DatLich.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Vaccine người dân đánh dấu quan tâm (nút trái tim ở trang vaccine).</summary>
public interface IVaccineQuanTamService
{
    Task<List<VaccineQuanTamResponse>> LayCuaToiAsync(CancellationToken ct = default);

    /// <summary>Bật/tắt quan tâm; trả về true nếu sau thao tác vaccine đang được quan tâm.</summary>
    Task<bool> DoiTrangThaiAsync(string maVaccine, CancellationToken ct = default);
}
