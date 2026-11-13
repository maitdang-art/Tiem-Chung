using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Dtos.TaiCoSo.Requests;

/// <summary>Lọc hàng chờ tiếp nhận: theo ngày hẹn (bỏ trống = mọi ngày), trạng thái và từ khóa (số đơn / SĐT / họ tên).</summary>
public class PhieuTaiCoSoQuery : BaseQuery
{
    public DateOnly? Ngay { get; set; }

    [MaxLength(30)]
    public string? TrangThai { get; set; }
}

public record TuChoiPhieuRequest(
    [Required(ErrorMessage = "Nhập lý do từ chối."), StringLength(500)] string LyDo);

public record ThuTienRequest(
    [Required, RegularExpression("^(TIEN_MAT|CHUYEN_KHOAN|THE)$", ErrorMessage = "Phương thức thanh toán không hợp lệ.")]
    string PhuongThuc,
    [StringLength(100)] string? MaGiaoDich);

public record LapHoaDonRequest(
    [Range(0, 99, ErrorMessage = "Thuế suất từ 0 đến 99%.")] decimal ThueSuat = ThueHoaDon.ThueSuatMacDinh);

/// <summary>Quyết định của bác sĩ cho một mũi trong phiếu.</summary>
public record ChiDinhMuiRequest(
    string MaChiTiet,
    [Required, RegularExpression("^(DUOC_CHI_DINH|TAM_HOAN|CHONG_CHI_DINH)$", ErrorMessage = "Chỉ định không hợp lệ.")]
    string TrangThai);

public record KhamSangLocRequest(
    [Range(0.5, 300, ErrorMessage = "Cân nặng không hợp lệ.")] decimal? CanNang,
    [Range(34, 43, ErrorMessage = "Nhiệt độ từ 34 đến 43 °C.")] decimal NhietDo,
    [StringLength(20), RegularExpression(@"^\d{2,3}/\d{2,3}$", ErrorMessage = "Huyết áp dạng 120/80.")] string? HuyetAp,
    [Range(30, 250, ErrorMessage = "Nhịp tim không hợp lệ.")] int? NhipTim,
    string? KetQuaKham,
    [Required(ErrorMessage = "Chọn kết luận."),
     RegularExpression("^(DU_DIEU_KIEN|TAM_HOAN|CHONG_CHI_DINH|CHUYEN_BENH_VIEN)$", ErrorMessage = "Kết luận không hợp lệ.")]
    string KetLuan,
    bool CamKetTiem,
    // Bác sĩ vẫn chỉ định tiêm dù thân nhiệt ≥ 37,5 °C (phải ghi lý do)
    bool BoQuaCanhBaoSot,
    [StringLength(500)] string? LyDoBoQuaCanhBaoSot,
    [Required, MinLength(1, ErrorMessage = "Chọn chỉ định cho từng mũi.")] List<ChiDinhMuiRequest> ChiDinh);

public record TiemMuiRequest(
    // Bỏ trống = dùng lô gợi ý (hết hạn sớm nhất trước)
    string? MaLo,
    [Required(ErrorMessage = "Chọn vị trí tiêm."),
     RegularExpression("^(BAP_TAY_TRAI|BAP_TAY_PHAI|DUI_TRAI|DUI_PHAI|UONG)$", ErrorMessage = "Vị trí tiêm không hợp lệ.")]
    string ViTriTiem);

public record KetThucTheoDoiRequest(
    bool CoPhanUng,
    [RegularExpression("^(THONG_THUONG|NANG)$", ErrorMessage = "Mức độ phản ứng không hợp lệ.")] string? MucDo,
    string? MoTaPhanUng,
    string? XuLy,
    [Required(ErrorMessage = "Chọn kết luận."),
     RegularExpression("^(BINH_THUONG|ON_DINH_SAU_XU_LY|CHUYEN_VIEN)$", ErrorMessage = "Kết luận không hợp lệ.")]
    string KetLuan);
