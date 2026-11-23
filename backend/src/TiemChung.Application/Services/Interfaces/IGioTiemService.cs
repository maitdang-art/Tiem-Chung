using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Danh sách đăng ký tiêm (giỏ) của người dân: vaccine dịch vụ đã chọn cho từng hồ sơ, chờ đặt lịch.</summary>
public interface IGioTiemService
{
    /// <summary>Giỏ của tài khoản hiện tại, nhóm theo hồ sơ, kèm điều kiện tiêm của từng vaccine.</summary>
    Task<List<GioTiemHoSoResponse>> LayCuaToiAsync(CancellationToken ct = default);

    Task<int> DemAsync(CancellationToken ct = default);

    /// <summary>
    /// Chỉ nhận vaccine dịch vụ mà Rule Engine cho phép (độ tuổi, khoảng cách mũi, số mũi tối đa); không nhận hai vaccine
    /// phòng trùng bệnh trong giỏ của cùng một hồ sơ hoặc trùng với phiếu đang chờ tiêm.
    /// </summary>
    Task ThemAsync(ThemVaoGioRequest request, CancellationToken ct = default);

    Task XoaAsync(string maHoSo, string maVaccine, CancellationToken ct = default);
}
