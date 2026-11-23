namespace TiemChung.Application.Services.LichTiem;

/// <summary>Diễn đạt độ tuổi (tính bằng tháng) thành chữ cho thông báo.</summary>
internal static class DoTuoiQuyTac
{
    public static string Thang(int thang) =>
        thang < 24 || thang % 12 != 0 ? $"{thang} tháng tuổi" : $"{thang / 12} tuổi";

    public static string MoTa(int? tu, int? den) => (tu, den) switch
    {
        (null or 0, null) => "mọi lứa tuổi",
        (null or 0, { } d) => $"đến {Thang(d)}",
        ({ } t, null) => $"từ {Thang(t)}",
        ({ } t, { } d) => $"từ {Thang(t)} đến {Thang(d)}",
    };
}
