using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Điều dưỡng: thực hiện tiêm từng mũi đã được chỉ định và theo dõi phản ứng sau tiêm (tối thiểu 30 phút).</summary>
public interface ITiemChungService
{
    /// <summary>Phiếu đã khám xong, còn mũi chờ tiêm tại cơ sở.</summary>
    Task<List<PhieuTaiCoSoResponse>> HangChoAsync(string? tuKhoa, CancellationToken ct = default);

    /// <summary>Chi tiết phiếu kèm kết quả khám và các lô vaccine dùng được cho từng mũi.</summary>
    Task<PhieuTiemResponse> LayAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>
    /// Tiêm một mũi: ghi lịch sử tiêm, trừ tồn kho lô (mặc định lô hết hạn sớm nhất), bắt đầu theo dõi sau tiêm.
    /// Trả về mã lượt theo dõi.
    /// </summary>
    Task<string> TiemAsync(string maChiTiet, TiemMuiRequest request, CancellationToken ct = default);

    /// <summary>Không tiêm mũi đã chỉ định (người tiêm từ chối, về sớm…): mũi → DA_HUY.</summary>
    Task HuyMuiAsync(string maChiTiet, CancellationToken ct = default);

    /// <summary>Những người đang theo dõi sau tiêm tại cơ sở.</summary>
    Task<List<TheoDoiResponse>> DangTheoDoiAsync(CancellationToken ct = default);

    /// <summary>
    /// Kết thúc theo dõi (đủ 30 phút, hoặc sớm hơn khi có phản ứng nặng) → lịch sử tiêm HOAN_TAT.
    /// Phiếu xong hết thì chuyển HOAN_THANH, ghi nhận hoàn tiền mũi không tiêm và gửi dặn dò cho người đặt.
    /// </summary>
    Task KetThucTheoDoiAsync(string maTheoDoi, KetThucTheoDoiRequest request, CancellationToken ct = default);
}
