using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;

namespace TiemChung.Application.Dtos.Vaccine.Requests;

/// <summary>Tìm kiếm vaccine: Filter khớp tên vaccine hoặc tên bệnh phòng ngừa.</summary>
public class VaccineQuery : BaseQuery
{
    public string? MaNhomBenh { get; set; }

    [RegularExpression("^(TCMR|DICH_VU)$", ErrorMessage = "Loại chương trình không hợp lệ.")]
    public string? LoaiChuongTrinh { get; set; }

    /// <summary>Tuổi người tiêm (tháng) – chỉ lấy vaccine có độ tuổi phù hợp.</summary>
    [Range(0, 1500, ErrorMessage = "Tuổi không hợp lệ.")]
    public int? TuoiThang { get; set; }
}

/// <summary>Danh sách vaccine cho quản trị viên (gồm cả vaccine đã ngừng).</summary>
public class QuanTriVaccineQuery : VaccineQuery
{
    public string? MaHang { get; set; }
    public bool? TrangThai { get; set; }
}

/// <summary>Một mũi trong phác đồ. Số thứ tự mũi lấy theo vị trí trong danh sách.</summary>
public record PhacDoRequest(
    [Range(0, 3650, ErrorMessage = "Khoảng cách từ 0 đến 3650 ngày.")] int KhoangCachNgay,
    [Range(0, 1500, ErrorMessage = "Tuổi tối thiểu không hợp lệ.")] int? DoTuoiToiThieu,
    [StringLength(255)] string? GhiChu);

/// <summary>Dùng cho cả thêm mới và cập nhật vaccine (nhóm bệnh và phác đồ được thay toàn bộ).</summary>
public record LuuVaccineRequest(
    [Required(ErrorMessage = "Nhập tên vaccine."), StringLength(200)] string TenVaccine,
    [Required(ErrorMessage = "Chọn hãng sản xuất.")] string MaHang,
    [Required(ErrorMessage = "Chọn chương trình.")] string MaChuongTrinh,
    [StringLength(100)] string? NguonGoc,
    [Range(0, 1500, ErrorMessage = "Độ tuổi không hợp lệ.")] int? DoTuoiTu,
    [Range(0, 1500, ErrorMessage = "Độ tuổi không hợp lệ.")] int? DoTuoiDen,
    [Range(0, 9_999_999_999, ErrorMessage = "Giá không hợp lệ.")] decimal Gia,
    string? ChongChiDinh,
    string? MoTa,
    bool TrangThai,
    [Required, MinLength(1, ErrorMessage = "Chọn ít nhất một bệnh phòng ngừa.")] List<string> DsMaNhomBenh,
    [Required, MinLength(1, ErrorMessage = "Nhập phác đồ tiêm (ít nhất 1 mũi).")] List<PhacDoRequest> DsPhacDo,
    [RegularExpression("^(LO|BOM_TIEM|ONG|TUYP)$", ErrorMessage = "Đơn vị tính không hợp lệ.")] string DonViTinh = "BOM_TIEM",
    [Range(1, 100, ErrorMessage = "Số liều mỗi đơn vị từ 1 đến 100.")] int SoLieuMoiDonVi = 1,
    [Range(0.01, 10, ErrorMessage = "Liều lượng (ml) không hợp lệ.")] decimal LieuLuong = 0.5m,
    [RegularExpression("^(TIEM_BAP|TIEM_DUOI_DA|TIEM_TRONG_DA|UONG)$", ErrorMessage = "Đường dùng không hợp lệ.")]
    string DuongDung = "TIEM_BAP");
