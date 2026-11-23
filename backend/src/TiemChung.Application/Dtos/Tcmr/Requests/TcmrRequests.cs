using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;

namespace TiemChung.Application.Dtos.Tcmr.Requests;

// ---------------- Chương trình & lịch TCMR quốc gia (quản trị) ----------------

public record CapNhatChuongTrinhRequest(
    [Required(ErrorMessage = "Nhập tên chương trình."), StringLength(200)] string TenChuongTrinh,
    bool MienPhi,
    [Range(0, 1200, ErrorMessage = "Độ tuổi không hợp lệ.")] int? DoTuoiTuThang,
    [Range(0, 1200, ErrorMessage = "Độ tuổi không hợp lệ.")] int? DoTuoiDenThang,
    [StringLength(200)] string? CoQuanBanHanh,
    string? MoTa,
    bool TrangThai);

/// <summary>Một mũi trong lịch TCMR quốc gia: vắc xin – mũi thứ – tháng tuổi.</summary>
public record LuuLichTcmrRequest(
    [Required(ErrorMessage = "Chọn vắc xin.")] string MaVaccine,
    [Range(1, 10, ErrorMessage = "Mũi thứ từ 1 đến 10.")] int MuiThu,
    [Range(0, 1200, ErrorMessage = "Tháng tuổi không hợp lệ.")] int DoTuoiThang,
    bool BatBuoc,
    string? GhiChu,
    // Đã xác nhận cảnh báo lệch độ tuổi (ví dụ tiêm sớm hơn chỉ định khi có dịch theo chỉ đạo của Bộ Y tế)
    bool BoQuaCanhBao = false);

// ---------------- Đợt tiêm (quản trị) ----------------

public class DotTiemQuery : BaseQuery
{
    public string? TrangThai { get; set; }
    public string? MaCoSo { get; set; }
}

public record DotVaccineRequest(
    [Required(ErrorMessage = "Chọn vắc xin.")] string MaVaccine,
    [Range(1, 100_000, ErrorMessage = "Số liều cấp phải lớn hơn 0.")] int SoLuongCap);

/// <summary>Dùng cho cả tạo mới và cập nhật đợt tiêm.</summary>
public record LuuDotTiemRequest(
    [Required(ErrorMessage = "Nhập tên đợt tiêm."), StringLength(200)] string TenDot,
    [Required(ErrorMessage = "Chọn cơ sở y tế.")] string MaCoSo,
    [Required(ErrorMessage = "Chọn ngày bắt đầu.")] DateOnly NgayBatDau,
    [Required(ErrorMessage = "Chọn ngày kết thúc.")] DateOnly NgayKetThuc,
    [Required(ErrorMessage = "Chọn giờ bắt đầu.")] TimeOnly GioBatDau,
    [Required(ErrorMessage = "Chọn giờ kết thúc.")] TimeOnly GioKetThuc,
    [Range(0, 1200, ErrorMessage = "Độ tuổi không hợp lệ.")] int? DoTuoiTuThang,
    [Range(0, 1200, ErrorMessage = "Độ tuổi không hợp lệ.")] int? DoTuoiDenThang,
    [Range(1, 100_000, ErrorMessage = "Số lượng tối đa phải lớn hơn 0.")] int SoLuongToiDa,
    [Required, MinLength(1, ErrorMessage = "Chọn ít nhất một vắc xin cho đợt.")] List<DotVaccineRequest> Vaccine,
    // Đã xác nhận cảnh báo lệch độ tuổi giữa đợt và vắc xin
    bool BoQuaCanhBao = false,
    // Phạm vi địa bàn (mã phường/xã) – chỉ dùng cho đợt của trung tâm; trống = toàn thành phố. Đợt của trạm tự lấy phường của trạm.
    List<string>? PhamVi = null);

public record DoiTrangThaiDotRequest(
    [Required, RegularExpression("^(SAP_DIEN_RA|DANG_DIEN_RA|TAM_DUNG|DA_KET_THUC|DA_HUY)$", ErrorMessage = "Trạng thái không hợp lệ.")]
    string TrangThai,
    [StringLength(500)] string? LyDo);

public class DangKyDotQuery : BaseQuery
{
    public string? TrangThai { get; set; }
}

// ---------------- Người dân ----------------

public record DangKyDotRequest(
    [Required(ErrorMessage = "Chọn hồ sơ người tiêm.")] string MaHoSo,
    [Required, MinLength(1, ErrorMessage = "Chọn ít nhất một mũi tiêm.")] List<string> MaVaccine);

public record HuyDangKyRequest([StringLength(500)] string? LyDo);

/// <summary>Cán bộ ghi kết quả liên hệ mời tiêm cho hồ sơ chưa có tài khoản.</summary>
public record CapNhatLienHeMoiTiemRequest(
    [Required, RegularExpression("^(CHO_LIEN_HE|DA_LIEN_HE|KHONG_LIEN_LAC_DUOC)$", ErrorMessage = "Kết quả liên hệ không hợp lệ.")] string TrangThai,
    [StringLength(255, ErrorMessage = "Ghi chú tối đa 255 ký tự.")] string? GhiChu);
