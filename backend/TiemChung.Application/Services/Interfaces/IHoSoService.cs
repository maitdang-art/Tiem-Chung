using TiemChung.Application.Dtos.HoSo.Requests;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.LichTiem.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Hồ sơ người được tiêm của tài khoản đang đăng nhập (bản thân, con, cha mẹ…).</summary>
public interface IHoSoService
{
    Task<List<HoSoResponse>> LayCuaToiAsync(CancellationToken ct = default);
    Task<HoSoResponse> LayAsync(Guid maHoSo, CancellationToken ct = default);
    Task<Guid> TaoAsync(LuuHoSoRequest request, CancellationToken ct = default);
    Task CapNhatAsync(Guid maHoSo, LuuHoSoRequest request, CancellationToken ct = default);
    Task XoaAsync(Guid maHoSo, CancellationToken ct = default);

    /// <summary>Sổ tiêm chủng điện tử: các mũi đã tiêm, mới nhất trước.</summary>
    Task<List<MuiDaTiemResponse>> SoTiemAsync(Guid maHoSo, CancellationToken ct = default);

    /// <summary>Lịch tiêm đề xuất do Rule Engine tính: lịch TCMR + mũi tiếp theo của vaccine dịch vụ đang tiêm dở.</summary>
    Task<List<MuiTiemDeXuatResponse>> LichDeXuatAsync(Guid maHoSo, CancellationToken ct = default);

    /// <summary>Báo 404 nếu hồ sơ không thuộc tài khoản hiện tại (nhân viên/quản trị được xem mọi hồ sơ).</summary>
    Task KiemTraQuyenAsync(Guid maHoSo, CancellationToken ct = default);
}
