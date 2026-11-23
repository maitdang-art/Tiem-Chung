using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Hubs;

/// <summary>
/// Kênh thời gian thực duy nhất của hệ thống (/hubs/app).
/// Mỗi kết nối tự vào nhóm của tài khoản; nhân viên tư vấn vào thêm nhóm nhận yêu cầu chat;
/// client gọi ThamGiaCuocTroChuyen để nhận tin nhắn của một cuộc trò chuyện.
/// </summary>
[Authorize]
public class AppHub(ICurrentUser currentUser, IAppDbContext db) : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (currentUser.MaTaiKhoan is { } ma)
            await Groups.AddToGroupAsync(Context.ConnectionId, NhomRealtime.TaiKhoan(ma));
        if (currentUser.VaiTro is VaiTros.LeTanThuNgan or VaiTros.QuanTriVien)
            await Groups.AddToGroupAsync(Context.ConnectionId, NhomRealtime.NhanVienTuVan);
        await base.OnConnectedAsync();
    }

    /// <summary>Chỉ nhân viên tư vấn / quản trị hoặc chính chủ cuộc trò chuyện được nghe tin nhắn của cuộc trò chuyện đó.</summary>
    public async Task ThamGiaCuocTroChuyen(string maCuocTroChuyen)
    {
        var laNhanVienTuVan = currentUser.VaiTro is VaiTros.LeTanThuNgan or VaiTros.QuanTriVien;
        if (!laNhanVienTuVan && !await db.CuocTroChuyen.AnyAsync(c =>
                c.MaCuocTroChuyen == maCuocTroChuyen && c.MaTaiKhoan == currentUser.MaTaiKhoan))
            throw new HubException("Không có quyền theo dõi cuộc trò chuyện này.");
        await Groups.AddToGroupAsync(Context.ConnectionId, NhomRealtime.CuocTroChuyen(maCuocTroChuyen));
    }

    public Task RoiCuocTroChuyen(string maCuocTroChuyen) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, NhomRealtime.CuocTroChuyen(maCuocTroChuyen));
}

public class SignalRRealtimeNotifier(IHubContext<AppHub> hub) : IRealtimeNotifier
{
    public Task GuiChoTaiKhoanAsync(string maTaiKhoan, string suKien, object duLieu) =>
        hub.Clients.Group(NhomRealtime.TaiKhoan(maTaiKhoan)).SendAsync(suKien, duLieu);

    public Task GuiChoNhomAsync(string nhom, string suKien, object duLieu) =>
        hub.Clients.Group(nhom).SendAsync(suKien, duLieu);
}
