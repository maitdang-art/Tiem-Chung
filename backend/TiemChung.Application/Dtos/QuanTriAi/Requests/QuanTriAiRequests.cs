using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Dtos.QuanTriAi.Requests;

/// <summary>Thông tin đi kèm tệp tài liệu (.txt/.md) tải lên kho tri thức.</summary>
public record TaoTaiLieuAiRequest(
    [Required(ErrorMessage = "Nhập tên tài liệu."), StringLength(200, ErrorMessage = "Tên tài liệu tối đa 200 ký tự.")] string TenTaiLieu,
    [Required(ErrorMessage = "Chọn loại tài liệu."),
     RegularExpression(LoaiTaiLieuAi.MauHopLe, ErrorMessage = "Loại tài liệu không hợp lệ.")] string LoaiTaiLieu);

public record DoiTrangThaiTaiLieuRequest(bool TrangThai);

public class TaiLieuAiQuery : BaseQuery
{
    [RegularExpression(LoaiTaiLieuAi.MauHopLe, ErrorMessage = "Loại tài liệu không hợp lệ.")]
    public string? LoaiTaiLieu { get; set; }
}

public record LuuCauHinhAiRequest(
    [Required(ErrorMessage = "Nhập tên cấu hình."), StringLength(100, ErrorMessage = "Tên cấu hình tối đa 100 ký tự.")] string TenCauHinh,
    [Required(ErrorMessage = "Nhập mã mô hình AI."), StringLength(100),
     RegularExpression("^[a-z0-9][a-z0-9.\\-]*$", ErrorMessage = "Mã mô hình chỉ gồm chữ thường, số, dấu chấm và gạch ngang (vd. claude-sonnet-5-5).")]
    string MoHinhAi,
    [Required(ErrorMessage = "Nhập prompt hệ thống."), StringLength(8000, ErrorMessage = "Prompt hệ thống tối đa 8000 ký tự.")] string PromptHeThong,
    [Range(0, 1, ErrorMessage = "Nhiệt độ từ 0 đến 1.")] decimal NhietDo);
