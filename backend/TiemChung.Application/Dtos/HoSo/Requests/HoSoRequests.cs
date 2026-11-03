using System.ComponentModel.DataAnnotations;

namespace TiemChung.Application.Dtos.HoSo.Requests;

/// <summary>Dùng cho cả tạo mới và cập nhật hồ sơ người tiêm.</summary>
public record LuuHoSoRequest(
    [Required(ErrorMessage = "Nhập họ tên."), StringLength(100)] string HoTen,
    [Required(ErrorMessage = "Chọn ngày sinh.")] DateOnly NgaySinh,
    [Required, RegularExpression("^(NAM|NU)$", ErrorMessage = "Giới tính không hợp lệ.")] string GioiTinh,
    [Required, RegularExpression("^(BAN_THAN|CON|CHA_ME|VO_CHONG|KHAC)$", ErrorMessage = "Quan hệ không hợp lệ.")] string QuanHe,
    [RegularExpression(@"^\d{12}$", ErrorMessage = "Mã định danh/CCCD gồm 12 chữ số.")] string? Cccd,
    [StringLength(255)] string? DiaChi,
    string? TienSuBenh,
    string? DiUng);
