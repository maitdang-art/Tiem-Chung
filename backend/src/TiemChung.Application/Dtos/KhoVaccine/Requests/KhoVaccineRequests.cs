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

/// <summary>
/// Nhập lô: nhập số đơn vị (lọ / bơm tiêm…), hệ thống quy ra liều = số đơn vị × số liều mỗi đơn vị.
/// Đơn vị và số liều mỗi đơn vị bỏ trống = lấy mặc định của vaccine. Nguồn cấp tự xác định theo chương trình của vaccine.
/// Số lô đã có tại cơ sở thì phải bật CongDon để cộng thêm vào lô đó.
/// </summary>
public record NhapLoRequest(
    [Required(ErrorMessage = "Chọn vaccine.")] string MaVaccine,
    [Required(ErrorMessage = "Chọn cơ sở y tế.")] string MaCoSo,
    [Required(ErrorMessage = "Nhập số lô."), StringLength(50)] string SoLo,
    DateOnly? NgaySanXuat,
    [Required(ErrorMessage = "Chọn hạn sử dụng.")] DateOnly HanSuDung,
    DateOnly? NgayNhap,
    [Range(1, 100_000, ErrorMessage = "Số đơn vị nhập phải lớn hơn 0.")] int SoDonVi,
    [RegularExpression("^(LO|BOM_TIEM|ONG|TUYP)$", ErrorMessage = "Đơn vị tính không hợp lệ.")] string? DonViTinh,
    [Range(1, 100, ErrorMessage = "Số liều mỗi đơn vị từ 1 đến 100.")] int? SoLieuMoiDonVi,
    bool CongDon = false);

/// <summary>Sau khi nhập chỉ sửa được các ngày (gõ nhầm); vaccine, cơ sở, số lô, số lượng không sửa – dùng báo hủy liều.</summary>
public record CapNhatLoRequest(
    DateOnly? NgaySanXuat,
    [Required(ErrorMessage = "Chọn hạn sử dụng.")] DateOnly HanSuDung,
    [Required(ErrorMessage = "Chọn ngày nhập.")] DateOnly NgayNhap);

/// <summary>Báo hủy liều hỏng / vỡ / hết hạn / lọ đa liều quá thời gian sau khi mở.</summary>
public record BaoHuyLieuRequest(
    [Range(1, 100_000, ErrorMessage = "Số liều hủy phải lớn hơn 0.")] int SoLieu,
    [Required(ErrorMessage = "Nhập lý do hủy."), StringLength(300)] string LyDo);
