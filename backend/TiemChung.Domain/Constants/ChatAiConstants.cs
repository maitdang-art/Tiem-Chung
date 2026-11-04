namespace TiemChung.Domain.Constants;

// Hằng riêng của module Chat & AI (bổ sung cho HangSo.cs, không sửa file chung).

/// <summary>Giá trị TaiLieuAi.loaiTaiLieu – khớp <see cref="LoaiTaiLieu.TatCa"/>.</summary>
public static class LoaiTaiLieuAi
{
    public const string VanBanPhapLuat = "VAN_BAN_PHAP_LUAT";
    public const string HuongDanYKhoa = "HUONG_DAN_Y_KHOA";
    public const string ThongTinVaccine = "THONG_TIN_VACCINE";
    public const string CauHoiThuongGap = "CAU_HOI_THUONG_GAP";

    /// <summary>Biểu thức dùng cho [RegularExpression] của request.</summary>
    public const string MauHopLe = "^(VAN_BAN_PHAP_LUAT|HUONG_DAN_Y_KHOA|THONG_TIN_VACCINE|CAU_HOI_THUONG_GAP)$";
}

/// <summary>Tên sự kiện SignalR của chat tư vấn (client nghe bằng useRealtimeEvent).</summary>
public static class SuKienChat
{
    /// <summary>Người dân bấm "Gặp nhân viên" – gửi tới nhóm NhanVienTuVan.</summary>
    public const string YeuCauHoTro = "yeuCauHoTro";

    /// <summary>Tin nhắn mới trong cuộc trò chuyện có nhân viên – gửi tới nhóm cuộc trò chuyện và người dân.</summary>
    public const string TinNhanMoi = "tinNhanMoi";

    /// <summary>Cuộc trò chuyện đổi trạng thái hoặc có tin chờ xử lý – gửi tới nhân viên tư vấn và người dân.</summary>
    public const string CapNhatCuocTroChuyen = "cuocTroChuyenCapNhat";
}

/// <summary>Giới hạn chống lạm dụng chat và chi phí gọi AI.</summary>
public static class GioiHanChat
{
    public const int DoDaiTinNhan = 1000;
    public const int SoTinNhanMoiPhut = 8;
    public const int SoCuocTroChuyenMoiGio = 20;
    /// <summary>Số tin nhắn gần nhất gửi kèm cho AI làm ngữ cảnh.</summary>
    public const int SoTinNhanNguCanh = 10;
    public const int SoGiayGiuaHaiLanGiaiThich = 30;
    public const int KichThuocTaiLieuToiDa = 2 * 1024 * 1024;
    public const string ThuMucTaiLieu = "tai-lieu";
}
