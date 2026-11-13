using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Bác sĩ: khám sàng lọc trước tiêm và chỉ định từng mũi (Nghị định 104/2016/NĐ-CP).</summary>
public interface IKhamSangLocService
{
    /// <summary>Phiếu đã check-in, đang chờ khám tại cơ sở – đến trước khám trước.</summary>
    Task<List<PhieuTaiCoSoResponse>> HangChoAsync(string? tuKhoa, CancellationToken ct = default);

    /// <summary>Hồ sơ, sổ tiêm và kết quả Rule Engine cho từng mũi đang chờ chỉ định.</summary>
    Task<PhieuKhamResponse> LayAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>
    /// Lưu kết quả khám + chỉ định từng mũi. Phiếu → CHO_TIEM nếu có mũi được chỉ định, ngược lại → TAM_HOAN
    /// (ghi nhận hoàn tiền nếu đã thanh toán). Trả về mã lượt khám.
    /// </summary>
    Task<string> KhamAsync(string maPhieu, KhamSangLocRequest request, CancellationToken ct = default);
}
