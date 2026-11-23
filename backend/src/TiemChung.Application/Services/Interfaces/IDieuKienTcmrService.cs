using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Xét một hồ sơ được tiêm những mũi nào trong một đợt TCMR (dựa trên Rule Engine).</summary>
public interface IDieuKienTcmrService
{
    /// <summary>
    /// Các mũi đến hạn/quá hạn theo lịch TCMR (tính tại ngày xét của đợt) có vắc xin trong đợt và qua được
    /// kiểm tra độ tuổi/khoảng cách mũi. Đợt phải được nạp kèm <c>DsDotTiemVaccine</c>.
    /// </summary>
    Task<List<MuiCoTheTiemResponse>> MuiCoTheTiemAsync(string maHoSo, DotTiemChung dot, CancellationToken ct = default);
}
