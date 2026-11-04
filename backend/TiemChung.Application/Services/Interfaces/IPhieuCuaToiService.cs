using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Phiếu đăng ký tiêm của người dân (cả phiếu dịch vụ theo khung giờ và phiếu TCMR theo đợt).</summary>
public interface IPhieuCuaToiService
{
    Task<BasePaginationResponse<PhieuTomTatResponse>> LayDanhSachAsync(PhieuCuaToiQuery query, CancellationToken ct = default);

    /// <summary>Chi tiết phiếu: người tiêm, cơ sở, lịch hẹn, các mũi, giao dịch thanh toán, kết quả khám sàng lọc.</summary>
    Task<PhieuChiTietResponse> LayChiTietAsync(Guid maPhieu, CancellationToken ct = default);

    /// <summary>
    /// Người dân hủy phiếu CHO_DUYET/DA_DUYET trước ngày hẹn: trả lại chỗ khung giờ; phiếu đã thanh toán thì ghi nhận hoàn tiền.
    /// </summary>
    Task HuyAsync(Guid maPhieu, HuyPhieuRequest request, CancellationToken ct = default);
}
