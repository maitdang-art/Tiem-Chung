namespace TiemChung.Domain.Constants;

// Các giá trị lưu trong cột VARCHAR trạng thái/loại (xem Phần 10 – mo_ta_co_so_du_lieu.md).
// Dùng hằng thay vì gõ chuỗi để tránh sai chính tả.

/// <summary>VaiTro.tenVaiTro – dùng làm role trong JWT.</summary>
public static class VaiTros
{
    public const string NguoiDan = "NGUOI_DAN";
    public const string LeTanThuNgan = "LE_TAN_THU_NGAN";
    public const string BacSi = "BAC_SI";
    public const string DieuDuong = "DIEU_DUONG";
    public const string QuanTriVien = "QUAN_TRI_VIEN";

    /// <summary>Chuỗi dùng cho [Authorize(Roles = ...)].</summary>
    public const string NhanVien = LeTanThuNgan + "," + BacSi + "," + DieuDuong;
    public const string NhanVienVaQuanTri = NhanVien + "," + QuanTriVien;
}

public static class TrangThaiTaiKhoan
{
    public const string ChuaKichHoat = "CHUA_KICH_HOAT";
    public const string HoatDong = "HOAT_DONG";
    public const string BiKhoa = "BI_KHOA";
}

public static class LoaiOtp
{
    public const int KichHoat = 1;
    public const int QuenMatKhau = 2;
}

public static class QuanHe
{
    public const string BanThan = "BAN_THAN";
    public const string Con = "CON";
    public const string ChaMe = "CHA_ME";
    public const string VoChong = "VO_CHONG";
    public const string Khac = "KHAC";
    public static readonly string[] TatCa = [BanThan, Con, ChaMe, VoChong, Khac];
}

public static class GioiTinh
{
    public const string Nam = "NAM";
    public const string Nu = "NU";
}

public static class LoaiChuongTrinh
{
    public const string Tcmr = "TCMR";
    public const string DichVu = "DICH_VU";
}

public static class LoaiPhuongXa
{
    public const string Phuong = "PHUONG";
    public const string Xa = "XA";
    public const string DacKhu = "DAC_KHU";
}

/// <summary>Kênh mời tiêm: qua tài khoản (thông báo web + email) hoặc cán bộ trạm liên hệ trực tiếp (hồ sơ không có tài khoản).</summary>
public static class KenhMoiTiem
{
    public const string TaiKhoan = "TAI_KHOAN";
    public const string LienHe = "LIEN_HE";
}

public static class TrangThaiMoiTiem
{
    public const string DaGui = "DA_GUI";
    public const string ChoLienHe = "CHO_LIEN_HE";
    public const string DaLienHe = "DA_LIEN_HE";
    public const string KhongLienLacDuoc = "KHONG_LIEN_LAC_DUOC";

    /// <summary>Kết quả cán bộ được ghi cho lời mời kênh liên hệ.</summary>
    public static readonly string[] KetQuaLienHe = [ChoLienHe, DaLienHe, KhongLienLacDuoc];
}

public static class TrangThaiDot
{
    public const string SapDienRa = "SAP_DIEN_RA";
    public const string DangDienRa = "DANG_DIEN_RA";
    public const string TamDung = "TAM_DUNG";
    public const string DaKetThuc = "DA_KET_THUC";
    public const string DaHuy = "DA_HUY";
}

public static class NguonCap
{
    public const string NhaNuocCap = "NHA_NUOC_CAP";
    public const string Mua = "MUA";
}

public static class TrangThaiPhieu
{
    /// <summary>Đã có lịch hẹn (đặt online / đăng ký đợt TCMR), chờ người dân đến – không cần duyệt.</summary>
    public const string DaDatLich = "DA_DAT_LICH";
    public const string ChoKham = "CHO_KHAM";      // đã đến quầy: check-in hoặc đăng ký tại quầy
    public const string ChoTiem = "CHO_TIEM";      // khám xong, có ít nhất 1 mũi được chỉ định
    public const string TamHoan = "TAM_HOAN";      // khám xong, không mũi nào tiêm được
    public const string HoanThanh = "HOAN_THANH";
    public const string DaHuy = "DA_HUY";
    /// <summary>Quá ngày hẹn (hoặc đợt đã kết thúc) mà người dân không đến – hệ thống tự chuyển hằng ngày.</summary>
    public const string QuaHan = "QUA_HAN";

    /// <summary>Phiếu còn giữ chỗ (tính vào số lượng đã đặt của khung giờ/đợt).</summary>
    public static readonly string[] ConHieuLuc = [DaDatLich, ChoKham, ChoTiem, HoanThanh];
}

public static class TrangThaiThanhToanPhieu
{
    public const string ChuaThanhToan = "CHUA_THANH_TOAN";
    public const string DaThanhToan = "DA_THANH_TOAN";
    public const string HoanTien = "HOAN_TIEN";
    public const string MienPhi = "MIEN_PHI";
}

public static class TrangThaiChiTiet
{
    public const string ChoTiem = "CHO_TIEM";
    public const string DuocChiDinh = "DUOC_CHI_DINH";
    public const string TamHoan = "TAM_HOAN";
    public const string ChongChiDinh = "CHONG_CHI_DINH";
    public const string DaTiem = "DA_TIEM";
    public const string DaHuy = "DA_HUY";
}

public static class PhuongThucThanhToan
{
    public const string VnPay = "VNPAY";
    public const string TienMat = "TIEN_MAT";
    public const string ChuyenKhoan = "CHUYEN_KHOAN";
    public const string The = "THE";
    public static readonly string[] TaiQuay = [TienMat, ChuyenKhoan, The];
}

public static class TrangThaiThanhToan
{
    public const string DangXuLy = "DANG_XU_LY";
    public const string ThanhCong = "THANH_CONG";
    public const string ThatBai = "THAT_BAI";
    public const string DaHoanTien = "DA_HOAN_TIEN";
}

public static class KetLuanKham
{
    public const string DuDieuKien = "DU_DIEU_KIEN";
    public const string TamHoan = "TAM_HOAN";
    public const string ChongChiDinh = "CHONG_CHI_DINH";
    public const string ChuyenBenhVien = "CHUYEN_BENH_VIEN";
}

public static class ViTriTiem
{
    public const string Uong = "UONG";
    public static readonly string[] TatCa = ["BAP_TAY_TRAI", "BAP_TAY_PHAI", "DUI_TRAI", "DUI_PHAI", Uong];

    /// <summary>Vị trí phải khớp đường dùng: vaccine uống chỉ chọn "Uống", vaccine tiêm không được chọn "Uống".</summary>
    public static bool KhopDuongDung(string viTri, string duongDung) => (viTri == Uong) == (duongDung == DuongDung.Uong);
}

/// <summary>Vaccine.duongDung – đường đưa vaccine vào cơ thể.</summary>
public static class DuongDung
{
    public const string TiemBap = "TIEM_BAP";
    public const string TiemDuoiDa = "TIEM_DUOI_DA";
    public const string TiemTrongDa = "TIEM_TRONG_DA";
    public const string Uong = "UONG";
    public static readonly string[] TatCa = [TiemBap, TiemDuoiDa, TiemTrongDa, Uong];
}

/// <summary>Đơn vị đóng gói của vaccine / lô vaccine.</summary>
public static class DonViTinh
{
    public const string Lo = "LO";
    public const string BomTiem = "BOM_TIEM";
    public const string Ong = "ONG";
    public const string Tuyp = "TUYP";
    public static readonly string[] TatCa = [Lo, BomTiem, Ong, Tuyp];

    public static string Ten(string donVi) => donVi switch
    {
        Lo => "lọ",
        BomTiem => "bơm tiêm",
        Ong => "ống",
        Tuyp => "tuýp",
        _ => donVi,
    };
}

public static class TrangThaiLichSu
{
    public const string DaTiem = "DA_TIEM";
    public const string HoanTat = "HOAN_TAT";   // đã theo dõi xong sau tiêm
    public const string NhapTuSoCu = "NHAP_TU_SO_CU";
}

public static class MucDoPhanUng
{
    public const string ThongThuong = "THONG_THUONG";
    public const string Nang = "NANG";
}

public static class LoaiThongBao
{
    public const string KetQuaDuyet = "KET_QUA_DUYET_DON";
    public const string NhacLichTiem = "NHAC_LICH_TIEM";
    public const string MoiTiemTcmr = "MOI_TIEM_TCMR";
    public const string DanDoSauTiem = "DAN_DO_SAU_TIEM";
    public const string PhieuMoi = "DON_MOI";
    public const string YeuCauHoTroChat = "YEU_CAU_HO_TRO_CHAT";
    public const string HeThong = "HE_THONG";
}

/// <summary>Trạng thái email trong hàng đợi gửi (bảng NhatKyEmail).</summary>
public static class TrangThaiEmail
{
    public const string ChoGui = "CHO_GUI";
    public const string DangGui = "DANG_GUI";
    public const string DaGui = "DA_GUI";
    public const string ThatBai = "THAT_BAI";
    /// <summary>Máy chủ chưa cấu hình SMTP: nội dung được ghi ra log thay vì gửi (môi trường phát triển).</summary>
    public const string ChuaCauHinh = "CHUA_CAU_HINH";
}

/// <summary>Loại email: OTP hoặc loại thông báo được gửi kèm email. Số ưu tiên lớn gửi trước.</summary>
public static class LoaiEmail
{
    public const string Otp = "OTP";

    public static int UuTien(string loai) => loai switch
    {
        Otp => 100,                       // người dùng đang chờ nhập mã
        LoaiThongBao.DanDoSauTiem => 60,
        LoaiThongBao.NhacLichTiem => 50,
        LoaiThongBao.KetQuaDuyet => 40,
        LoaiThongBao.MoiTiemTcmr => 30,
        _ => 20,
    };
}

public static class KenhGui
{
    public const string Web = "WEB";
    public const string Email = "EMAIL";
}

public static class CheDoChat
{
    public const string Ai = "AI";
    public const string NhanVien = "NHAN_VIEN";
}

public static class TrangThaiChat
{
    public const string DangChatAi = "DANG_CHAT_AI";
    public const string ChoNhanVien = "CHO_NHAN_VIEN";
    public const string DangHoTro = "DANG_HO_TRO";
    public const string DaDong = "DA_DONG";
}

public static class LoaiNguoiGui
{
    public const string NguoiDung = "NGUOI_DUNG";
    public const string Ai = "AI";
    public const string NhanVien = "NHAN_VIEN";
}

public static class LoaiTaiLieu
{
    public static readonly string[] TatCa = ["VAN_BAN_PHAP_LUAT", "HUONG_DAN_Y_KHOA", "THONG_TIN_VACCINE", "CAU_HOI_THUONG_GAP"];
}
