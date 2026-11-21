using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>
/// Mời tiêm TCMR theo địa bàn: hồ sơ thuộc phạm vi phường/xã của đợt, trong độ tuổi, có mũi đến hạn với vắc xin của đợt.
/// Hồ sơ có tài khoản → thông báo web + email; hồ sơ chưa có tài khoản → danh sách cần liên hệ cho cán bộ trạm.
/// Mỗi hồ sơ chỉ được mời 1 lần cho 1 đợt (bảng MoiTiem).
/// </summary>
public interface IMoiTiemService
{
    /// <summary>Đối tượng mời của đợt (kèm cờ đã mời/đã đăng ký) để xem trước.</summary>
    Task<XemTruocMoiTiemResponse> XemTruocAsync(string maDot, CancellationToken ct = default);

    /// <summary>Mời ngay những hồ sơ chưa được mời (người bấm là người thực hiện).</summary>
    Task<KetQuaMoiTiemResponse> GuiAsync(string maDot, CancellationToken ct = default);

    /// <summary>
    /// Tác vụ nền: mời cho các đợt đang mở, còn chỗ, bắt đầu trong <paramref name="soNgayMoiTruoc"/> ngày tới.
    /// Chạy lặp lại an toàn – chỉ mời hồ sơ mới đủ điều kiện. Trả tổng số lời mời mới.
    /// </summary>
    Task<int> TuDongMoiAsync(int soNgayMoiTruoc, CancellationToken ct = default);

    /// <summary>Đợt đang mở kèm số đã mời / cần liên hệ (lễ tân: chỉ đợt của cơ sở mình).</summary>
    Task<List<DotMoiTiemResponse>> LayDotAsync(CancellationToken ct = default);

    /// <summary>Hồ sơ chưa có tài khoản cần liên hệ mời tiêm của một đợt.</summary>
    Task<List<LienHeMoiTiemResponse>> LayCanLienHeAsync(string maDot, CancellationToken ct = default);

    /// <summary>Ghi kết quả liên hệ (đã liên hệ / không liên lạc được) và ghi chú.</summary>
    Task CapNhatLienHeAsync(string maMoiTiem, CapNhatLienHeMoiTiemRequest request, CancellationToken ct = default);
}
