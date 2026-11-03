namespace TiemChung.Application.Common.Utilities;

/// <summary>
/// Ngày giờ theo múi giờ Việt Nam (UTC+7). CSDL lưu TIMESTAMP ở UTC; còn lịch tiêm, khung giờ, ngày sinh
/// là ngày/giờ địa phương nên phải so sánh theo giờ Việt Nam.
/// </summary>
public static class GioVietNam
{
    private static readonly TimeSpan Lech = TimeSpan.FromHours(7);

    public static DateTime Now => DateTime.UtcNow + Lech;
    public static DateOnly Today => DateOnly.FromDateTime(Now);

    /// <summary>Tuổi tính theo số tháng tròn tại một ngày.</summary>
    public static int TuoiThang(DateOnly ngaySinh, DateOnly taiNgay)
    {
        var thang = (taiNgay.Year - ngaySinh.Year) * 12 + taiNgay.Month - ngaySinh.Month;
        return taiNgay.Day < ngaySinh.Day ? thang - 1 : thang;
    }

    /// <summary>Thời điểm UTC của một ngày + giờ địa phương.</summary>
    public static DateTime ToUtc(DateOnly ngay, TimeOnly gio) =>
        DateTime.SpecifyKind(ngay.ToDateTime(gio) - Lech, DateTimeKind.Utc);
}

/// <summary>Sinh mã dễ đọc cho người dân: TC20261105-0012, HD20261105-0003…</summary>
public static class MaHienThi
{
    public static string Tao(string tienTo) =>
        $"{tienTo}{GioVietNam.Now:yyyyMMdd}-{Random.Shared.Next(0, 10000):D4}{Random.Shared.Next(0, 100):D2}";
}
