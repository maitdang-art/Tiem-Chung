using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.KhoVaccine.Requests;
using TiemChung.Application.Dtos.KhoVaccine.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Kho vaccine theo lô tại từng cơ sở: nhập lô, điều chỉnh tồn, cảnh báo hết hạn / tồn thấp.</summary>
public interface IQuanLyKhoService
{
    /// <summary>Danh sách lô, hạn dùng gần nhất trước (xuất trước hết hạn trước).</summary>
    Task<BasePaginationResponse<LoVaccineResponse>> LayDanhSachAsync(KhoVaccineQuery query, CancellationToken ct = default);

    Task<Guid> NhapLoAsync(NhapLoRequest request, CancellationToken ct = default);
    Task CapNhatAsync(Guid maLo, CapNhatLoRequest request, CancellationToken ct = default);

    /// <summary>Chỉ xóa được lô nhập nhầm (chưa xuất dùng liều nào).</summary>
    Task XoaAsync(Guid maLo, CancellationToken ct = default);

    /// <summary>Lô sắp hết hạn / đã hết hạn còn hàng, lô hết hàng và vaccine tồn thấp (của một cơ sở hoặc toàn hệ thống).</summary>
    Task<CanhBaoKhoResponse> LayCanhBaoAsync(Guid? maCoSo, CancellationToken ct = default);
}
