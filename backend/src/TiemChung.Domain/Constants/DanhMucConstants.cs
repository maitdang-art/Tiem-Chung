namespace TiemChung.Domain.Constants;

// Hằng của module Danh mục vaccine & Quản trị hệ thống (bổ sung cho HangSo.cs).

/// <summary>Ảnh minh họa vaccine tải lên qua IFileStorage.</summary>
public static class AnhVaccine
{
    public const string ThuMuc = "vaccine";
    public const long DungLuongToiDa = 2 * 1024 * 1024;
    public static readonly string[] DuoiChoPhep = [".jpg", ".jpeg", ".png", ".webp"];
}

/// <summary>Ngưỡng cảnh báo kho vaccine.</summary>
public static class CanhBaoKho
{
    /// <summary>Lô còn hạn dưới hoặc bằng số ngày này được coi là sắp hết hạn.</summary>
    public const int SoNgaySapHetHan = 30;

    /// <summary>Tổng tồn (còn hạn) của một vaccine tại một cơ sở dưới hoặc bằng ngưỡng này là tồn kho thấp.</summary>
    public const int TonThap = 20;
}

/// <summary>Giới hạn khi quản trị viên sinh khung giờ hàng loạt / xem thống kê.</summary>
public static class GioiHanQuanTri
{
    public const int SoNgayKhungGioToiDa = 62;
    public const int SoNgayThongKeToiDa = 366;
    public const int SoNgayThongKeMacDinh = 30;
    public const int SoVaccineTop = 10;
}
