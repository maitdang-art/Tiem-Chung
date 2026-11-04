namespace TiemChung.Application.Common.Ai;

/// <summary>
/// Giữ chỉ mục kho tri thức trong bộ nhớ (đăng ký Singleton) để không phải đọc lại file ở mỗi câu hỏi.
/// Bị xóa khi quản trị viên thêm/sửa/xóa tài liệu; tự hết hạn sau một khoảng thời gian để an toàn.
/// </summary>
public sealed class BoNhoChiMucTriThuc
{
    private static readonly TimeSpan ThoiHan = TimeSpan.FromMinutes(30);

    private readonly SemaphoreSlim _khoa = new(1, 1);
    private volatile ChiMuc? _hienTai;
    private int _phienBan;

    private sealed record ChiMuc(ChiMucTriThuc GiaTri, DateTime TaoLuc);

    public async Task<ChiMucTriThuc> LayAsync(Func<Task<ChiMucTriThuc>> taoMoi)
    {
        if (ConHan(_hienTai) is { } coSan) return coSan;

        await _khoa.WaitAsync();
        try
        {
            if (ConHan(_hienTai) is { } vuaTao) return vuaTao;
            var phienBan = Volatile.Read(ref _phienBan);
            var moi = await taoMoi();
            // Tài liệu đổi trong lúc đang tạo -> không lưu bản cũ, lần sau tạo lại
            if (phienBan == Volatile.Read(ref _phienBan)) _hienTai = new ChiMuc(moi, DateTime.UtcNow);
            return moi;
        }
        finally
        {
            _khoa.Release();
        }
    }

    public void LamMoi()
    {
        Interlocked.Increment(ref _phienBan);
        _hienTai = null;
    }

    private static ChiMucTriThuc? ConHan(ChiMuc? chiMuc) =>
        chiMuc is not null && DateTime.UtcNow - chiMuc.TaoLuc < ThoiHan ? chiMuc.GiaTri : null;
}
