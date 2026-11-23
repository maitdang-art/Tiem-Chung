using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.KhoVaccine.Requests;
using TiemChung.Application.Dtos.KhoVaccine.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Lô vaccine ở mức phục vụ tiêm chủng: nhập lô (theo đơn vị → liều), báo hủy liều, cảnh báo hết hạn / tồn thấp.</summary>
public interface IQuanLyKhoService
{
    /// <summary>Danh sách lô, hạn dùng gần nhất trước (xuất trước hết hạn trước).</summary>
    Task<BasePaginationResponse<LoVaccineResponse>> LayDanhSachAsync(KhoVaccineQuery query, CancellationToken ct = default);

    /// <summary>Số lô đã có trong hệ thống (để điền sẵn ngày sản xuất / hạn dùng, biết sẽ cộng dồn hay tạo lô mới). Null = lô mới.</summary>
    Task<TraCuuSoLoResponse?> TraCuuSoLoAsync(string maVaccine, string soLo, string? maCoSo, CancellationToken ct = default);

    Task<string> NhapLoAsync(NhapLoRequest request, CancellationToken ct = default);

    /// <summary>Chỉ sửa các ngày gõ nhầm; số lượng chỉ thay đổi qua tiêm và báo hủy liều.</summary>
    Task CapNhatAsync(string maLo, CapNhatLoRequest request, CancellationToken ct = default);

    /// <summary>Giảm tồn do liều hỏng / vỡ / hết hạn, ghi lại lý do và người báo.</summary>
    Task BaoHuyLieuAsync(string maLo, BaoHuyLieuRequest request, CancellationToken ct = default);

    /// <summary>Chỉ xóa được lô nhập nhầm (chưa xuất dùng liều nào).</summary>
    Task XoaAsync(string maLo, CancellationToken ct = default);

    /// <summary>Lô sắp hết hạn / đã hết hạn còn hàng, lô hết hàng và vaccine tồn thấp (của một cơ sở hoặc toàn hệ thống).</summary>
    Task<CanhBaoKhoResponse> LayCanhBaoAsync(string? maCoSo, CancellationToken ct = default);
}
