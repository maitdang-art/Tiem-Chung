using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Phiếu đăng ký tiêm của người dân (cả phiếu dịch vụ theo khung giờ và phiếu TCMR theo đợt).</summary>
public interface IPhieuCuaToiService
{
    Task<BasePaginationResponse<PhieuTomTatResponse>> LayDanhSachAsync(PhieuCuaToiQuery query, CancellationToken ct = default);

    /// <summary>Chi tiết phiếu: người tiêm, cơ sở, lịch hẹn, các mũi, giao dịch thanh toán, kết quả khám sàng lọc.</summary>
    Task<PhieuChiTietResponse> LayChiTietAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>
    /// Người dân hủy phiếu CHO_DUYET/DA_DUYET trước ngày hẹn: trả lại chỗ khung giờ; phiếu đã thanh toán thì ghi nhận hoàn tiền.
    /// </summary>
    Task HuyAsync(string maPhieu, HuyPhieuRequest request, CancellationToken ct = default);

    /// <summary>
    /// Đổi khung giờ hẹn của phiếu dịch vụ CHO_DUYET/YEU_CAU_BO_SUNG: giữ chỗ khung giờ mới, trả chỗ cũ,
    /// kiểm tra lại Rule Engine theo ngày mới; phiếu về CHO_DUYET và báo lễ tân cơ sở mới.
    /// </summary>
    Task DoiLichHenAsync(string maPhieu, DoiLichHenRequest request, CancellationToken ct = default);
}
