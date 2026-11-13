using TiemChung.Application.Dtos.Tcmr.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Mời tiêm TCMR: tìm hồ sơ trong độ tuổi của đợt có mũi đến hạn và gửi thông báo cho chủ tài khoản.</summary>
public interface IMoiTiemService
{
    /// <summary>Danh sách hồ sơ cần mời (kèm cờ đã mời/đã đăng ký) để quản trị viên xem trước.</summary>
    Task<XemTruocMoiTiemResponse> XemTruocAsync(string maDot, CancellationToken ct = default);

    /// <summary>Gửi lời mời (1 thông báo/tài khoản/đợt, bỏ qua tài khoản đã mời và hồ sơ đã đăng ký). Trả số tài khoản được mời.</summary>
    Task<int> GuiAsync(string maDot, CancellationToken ct = default);
}
