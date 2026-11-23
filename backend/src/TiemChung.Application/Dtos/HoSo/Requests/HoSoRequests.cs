using System.ComponentModel.DataAnnotations;

namespace TiemChung.Application.Dtos.HoSo.Requests;

/// <summary>Dùng cho cả tạo mới và cập nhật hồ sơ người tiêm.</summary>
public record LuuHoSoRequest(
    [Required(ErrorMessage = "Nhập họ tên."), StringLength(100)] string HoTen,
    [Required(ErrorMessage = "Chọn ngày sinh.")] DateOnly NgaySinh,
    [Required, RegularExpression("^(NAM|NU)$", ErrorMessage = "Giới tính không hợp lệ.")] string GioiTinh,
    [Required, RegularExpression("^(BAN_THAN|CON|CHA_ME|VO_CHONG|KHAC)$", ErrorMessage = "Quan hệ không hợp lệ.")] string QuanHe,
    [RegularExpression(@"^\d{12}$", ErrorMessage = "Số định danh cá nhân / CCCD gồm 12 chữ số.")] string? SoDinhDanh,
    [StringLength(255)] string? DiaChi,
    string? TienSuBenh,
    string? DiUng,
    // Phường/xã thường trú – căn cứ mời tiêm chủng mở rộng theo địa bàn
    [StringLength(10)] string? MaPhuongXa = null);

/// <summary>
/// Liên kết hồ sơ đã được tạo tại quầy (chưa có tài khoản) vào tài khoản đang đăng nhập.
/// Tìm theo số định danh hoặc mã liên kết in trên phiếu; ngày sinh phải khớp.
/// Tìm theo số định danh mà không có mã liên kết thì SĐT tài khoản phải trùng SĐT người liên hệ lễ tân đã ghi.
/// </summary>
public record LienKetHoSoRequest(
    [RegularExpression(@"^\d{12}$", ErrorMessage = "Số định danh cá nhân / CCCD gồm 12 chữ số.")] string? SoDinhDanh,
    [StringLength(12)] string? MaLienKet,
    [Required(ErrorMessage = "Nhập ngày sinh của người tiêm.")] DateOnly NgaySinh,
    [Required, RegularExpression("^(BAN_THAN|CON|CHA_ME|VO_CHONG|KHAC)$", ErrorMessage = "Quan hệ không hợp lệ.")] string QuanHe);
