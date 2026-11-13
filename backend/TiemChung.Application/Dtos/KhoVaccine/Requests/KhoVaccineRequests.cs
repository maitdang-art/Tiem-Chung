using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;

namespace TiemChung.Application.Dtos.KhoVaccine.Requests;

/// <summary>Lọc lô vaccine: Filter khớp số lô hoặc tên vaccine.</summary>
public class KhoVaccineQuery : BaseQuery
{
    public string? MaCoSo { get; set; }
    public string? MaVaccine { get; set; }

    /// <summary>Chỉ lô còn hàng và hết hạn trong vòng 30 ngày tới.</summary>
    public bool? SapHetHan { get; set; }

    /// <summary>Chỉ lô đã hết hàng (tồn = 0).</summary>
    public bool? HetHang { get; set; }
}

public record NhapLoRequest(
    [Required(ErrorMessage = "Chọn vaccine.")] string MaVaccine,
    [Required(ErrorMessage = "Chọn cơ sở y tế.")] string MaCoSo,
    [Required(ErrorMessage = "Nhập số lô."), StringLength(50)] string SoLo,
    DateOnly? NgaySanXuat,
    [Required(ErrorMessage = "Chọn hạn sử dụng.")] DateOnly HanSuDung,
    DateOnly? NgayNhap,
    [Required, RegularExpression("^(NHA_NUOC_CAP|MUA)$", ErrorMessage = "Nguồn cấp không hợp lệ.")] string NguonCap,
    [Range(1, 1_000_000, ErrorMessage = "Số lượng nhập phải lớn hơn 0.")] int SoLuongNhap,
    [StringLength(50)] string? QuyCachDongGoi,
    [Range(1, 100, ErrorMessage = "Số liều mỗi lọ từ 1 đến 100.")] int SoLieuMoiLo);

/// <summary>Sửa thông tin lô hoặc điều chỉnh tồn sau kiểm kê (không đổi vaccine / cơ sở).</summary>
public record CapNhatLoRequest(
    [Required(ErrorMessage = "Nhập số lô."), StringLength(50)] string SoLo,
    DateOnly? NgaySanXuat,
    [Required(ErrorMessage = "Chọn hạn sử dụng.")] DateOnly HanSuDung,
    [Required, RegularExpression("^(NHA_NUOC_CAP|MUA)$", ErrorMessage = "Nguồn cấp không hợp lệ.")] string NguonCap,
    [Range(1, 1_000_000, ErrorMessage = "Số lượng nhập phải lớn hơn 0.")] int SoLuongNhap,
    [Range(0, 1_000_000, ErrorMessage = "Số lượng tồn không hợp lệ.")] int SoLuongTon,
    [StringLength(50)] string? QuyCachDongGoi,
    [Range(1, 100, ErrorMessage = "Số liều mỗi lọ từ 1 đến 100.")] int SoLieuMoiLo);
