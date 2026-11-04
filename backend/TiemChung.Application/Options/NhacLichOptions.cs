namespace TiemChung.Application.Options;

/// <summary>Cấu hình tác vụ nền nhắc lịch tiêm (section "NhacLich"; không khai báo thì dùng giá trị mặc định).</summary>
public class NhacLichOptions
{
    public const string Section = "NhacLich";

    public bool BatTat { get; set; } = true;

    /// <summary>Chu kỳ chạy (phút). Mỗi lần chạy không gửi trùng nên chạy dày hơn cũng an toàn.</summary>
    public int ChuKyPhut { get; set; } = 60;

    /// <summary>Chờ sau khi khởi động ứng dụng rồi mới chạy lần đầu (giây).</summary>
    public int TreKhoiDongGiay { get; set; } = 60;
}
