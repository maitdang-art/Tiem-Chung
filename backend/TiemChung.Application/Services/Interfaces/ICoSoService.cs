using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.DanhMuc.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Cơ sở y tế (trung tâm tiêm chủng, trạm y tế phường).</summary>
public interface ICoSoService
{
    /// <summary>Công khai – chỉ cơ sở đang hoạt động.</summary>
    Task<List<CoSoResponse>> LayDangHoatDongAsync(CancellationToken ct = default);

    /// <summary>Quản trị – mọi cơ sở, kể cả đã ngừng.</summary>
    Task<List<CoSoResponse>> LayTatCaAsync(CancellationToken ct = default);

    Task<Guid> TaoAsync(LuuCoSoRequest request, CancellationToken ct = default);
    Task CapNhatAsync(Guid maCoSo, LuuCoSoRequest request, CancellationToken ct = default);
    Task DoiTrangThaiAsync(Guid maCoSo, bool trangThai, CancellationToken ct = default);

    /// <summary>Chỉ xóa được cơ sở chưa có dữ liệu (nhân viên, khung giờ, kho, phiếu…); còn lại báo 409.</summary>
    Task XoaAsync(Guid maCoSo, CancellationToken ct = default);
}
