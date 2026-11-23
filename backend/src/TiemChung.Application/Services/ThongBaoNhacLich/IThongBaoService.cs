using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.ThongBao;

namespace TiemChung.Application.Services.ThongBaoNhacLich;

public interface IThongBaoService
{
    /// <summary>Lưu thông báo và đẩy ngay tới trình duyệt người nhận (sự kiện SignalR "thongBaoMoi").</summary>
    Task<string?> TaoAsync(TaoThongBaoRequest request, CancellationToken ct = default);

    /// <summary>Gửi cùng một thông báo cho nhiều người (mời tiêm TCMR…).</summary>
    Task<int> TaoNhieuAsync(IEnumerable<TaoThongBaoRequest> requests, CancellationToken ct = default);

    /// <summary>Báo cho mọi lễ tân đang hoạt động của một cơ sở (phiếu mới, người dân đổi lịch…).</summary>
    Task<int> GuiChoLeTanCoSoAsync(string maCoSo, string tieuDe, string noiDung, string loaiThongBao, string? maPhieu,
        CancellationToken ct = default);

    Task<BasePaginationResponse<ThongBaoResponse>> LayCuaToiAsync(ThongBaoQuery query, CancellationToken ct = default);
    Task<int> DemChuaDocAsync(CancellationToken ct = default);
    Task DanhDauDaDocAsync(string maThongBao, CancellationToken ct = default);
    Task DanhDauTatCaDaDocAsync(CancellationToken ct = default);
}
