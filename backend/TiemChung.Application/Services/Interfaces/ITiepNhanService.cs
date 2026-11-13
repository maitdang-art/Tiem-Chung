using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>
/// Lễ tân – bước 1 "đăng ký tại quầy": hàng chờ phiếu của cơ sở, check-in lịch hẹn đã đặt online,
/// đăng ký mới cho khách đến trực tiếp, hủy lịch hẹn. Không có bước duyệt phiếu.
/// </summary>
public interface ITiepNhanService
{
    Task<BasePaginationResponse<PhieuTaiCoSoResponse>> DanhSachAsync(PhieuTaiCoSoQuery query, CancellationToken ct = default);

    /// <summary>Số phiếu theo từng trạng thái (cùng bộ lọc ngày + từ khóa) để hiện trên các tab.</summary>
    Task<Dictionary<string, int>> DemTheoTrangThaiAsync(DateOnly? ngay, string? tuKhoa, CancellationToken ct = default);

    Task<PhieuTaiCoSoResponse> LayAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>Khách đặt online đến đúng ngày hẹn: DA_DAT_LICH → CHO_KHAM.</summary>
    Task CheckInAsync(string maPhieu, CancellationToken ct = default);

    /// <summary>Hủy lịch hẹn khách chưa đến: → DA_HUY, trả chỗ khung giờ, ghi nhận hoàn tiền nếu đã trả online.</summary>
    Task HuyAsync(string maPhieu, HuyPhieuTaiCoSoRequest request, CancellationToken ct = default);

    /// <summary>Tạo hồ sơ cho khách đến trực tiếp, chưa cần tài khoản (kèm mã liên kết để sau này nhận về tài khoản).</summary>
    Task<HoSoResponse> TaoHoSoTaiQuayAsync(TaoHoSoTaiQuayRequest request, CancellationToken ct = default);

    /// <summary>Khung giờ hôm nay của cơ sở (để chọn khi đăng ký tại quầy).</summary>
    Task<List<KhungGioHomNayResponse>> KhungGioHomNayAsync(CancellationToken ct = default);

    /// <summary>Đăng ký tiêm tại quầy: kiểm tra điều kiện như đặt online, phiếu tạo xong vào thẳng CHO_KHAM.</summary>
    Task<DangKyTaiQuayResponse> DangKyTaiQuayAsync(DangKyTaiQuayRequest request, CancellationToken ct = default);
}
