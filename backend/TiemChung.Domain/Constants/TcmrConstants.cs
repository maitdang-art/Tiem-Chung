namespace TiemChung.Domain.Constants;

/// <summary>Quy tắc của module tiêm chủng mở rộng (đợt tiêm, đăng ký, nhắc lịch).</summary>
public static class TcmrConstants
{
    /// <summary>Tiền tố số phiếu TCMR (phiếu dịch vụ dùng tiền tố khác).</summary>
    public const string TienToSoDon = "TC";

    /// <summary>Đợt đang nhận đăng ký / được hiển thị cho người dân.</summary>
    public static readonly string[] TrangThaiDotMo = [TrangThaiDot.SapDienRa, TrangThaiDot.DangDienRa];

    /// <summary>Phiếu đã đăng ký nhưng chưa tiêm xong – bị hủy theo khi đợt bị hủy, nhận thông báo khi đợt tạm dừng.</summary>
    public static readonly string[] TrangThaiPhieuChuaXong =
        [TrangThaiPhieu.ChoDuyet, TrangThaiPhieu.DaDuyet, TrangThaiPhieu.ChoKham, TrangThaiPhieu.ChoTiem];

    /// <summary>Phiếu người dân còn tự hủy được (chưa check-in).</summary>
    public static readonly string[] TrangThaiPhieuDuocHuy = [TrangThaiPhieu.ChoDuyet, TrangThaiPhieu.DaDuyet];

    /// <summary>Trạng thái đợt được phép chuyển tới từ mỗi trạng thái.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> ChuyenTrangThaiDot = new Dictionary<string, string[]>
    {
        [TrangThaiDot.SapDienRa] = [TrangThaiDot.DangDienRa, TrangThaiDot.TamDung, TrangThaiDot.DaHuy],
        [TrangThaiDot.DangDienRa] = [TrangThaiDot.TamDung, TrangThaiDot.DaKetThuc, TrangThaiDot.DaHuy],
        [TrangThaiDot.TamDung] = [TrangThaiDot.SapDienRa, TrangThaiDot.DangDienRa, TrangThaiDot.DaKetThuc, TrangThaiDot.DaHuy],
        [TrangThaiDot.DaKetThuc] = [],
        [TrangThaiDot.DaHuy] = [],
    };

    public static readonly IReadOnlyDictionary<string, string> TenTrangThaiDot = new Dictionary<string, string>
    {
        [TrangThaiDot.SapDienRa] = "Sắp diễn ra",
        [TrangThaiDot.DangDienRa] = "Đang diễn ra",
        [TrangThaiDot.TamDung] = "Tạm dừng",
        [TrangThaiDot.DaKetThuc] = "Đã kết thúc",
        [TrangThaiDot.DaHuy] = "Đã hủy",
    };

    /// <summary>Nhắc mũi tiếp theo khi ngày hẹn còn trong số ngày này.</summary>
    public const int SoNgayNhacTruocMuiTiep = 3;

    /// <summary>
    /// Tiêu đề thông báo nhắc lịch. Bảng ThongBao không có cột trỏ tới lịch sử tiêm nên tác vụ nhắc lịch
    /// dựa vào (mã phiếu, loại, tiêu đề) để không gửi trùng.
    /// </summary>
    public const string TieuDeNhacLichHen = "Nhắc lịch tiêm ngày mai";
    public const string TieuDeNhacMuiTiep = "Sắp đến hẹn tiêm";
}
