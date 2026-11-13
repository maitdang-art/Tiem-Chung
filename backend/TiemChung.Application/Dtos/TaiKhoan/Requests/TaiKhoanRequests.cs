using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;

namespace TiemChung.Application.Dtos.TaiKhoan.Requests;

/// <summary>Lọc tài khoản: Filter khớp họ tên, số điện thoại, email hoặc CCCD.</summary>
public class TaiKhoanQuery : BaseQuery
{
    public string? VaiTro { get; set; }
    public string? TrangThai { get; set; }
    public string? MaCoSo { get; set; }
}

/// <summary>Quản trị viên tạo tài khoản nhân viên / quản trị (người dân tự đăng ký).</summary>
public record TaoTaiKhoanRequest(
    [Required(ErrorMessage = "Nhập họ tên."), StringLength(100)] string HoTen,
    [Required(ErrorMessage = "Nhập số điện thoại."), RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 số, bắt đầu bằng 0.")] string SoDienThoai,
    [EmailAddress(ErrorMessage = "Email không hợp lệ."), StringLength(100)] string? Email,
    [RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD gồm 12 chữ số.")] string? Cccd,
    [Required(ErrorMessage = "Chọn vai trò."), RegularExpression("^(LE_TAN_THU_NGAN|BAC_SI|DIEU_DUONG|QUAN_TRI_VIEN)$", ErrorMessage = "Vai trò không hợp lệ.")] string VaiTro,
    string? MaCoSo,
    [Required(ErrorMessage = "Nhập mật khẩu."), MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")] string MatKhau);

public record CapNhatTaiKhoanRequest(
    [Required(ErrorMessage = "Nhập họ tên."), StringLength(100)] string HoTen,
    [Required(ErrorMessage = "Nhập số điện thoại."), RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 số, bắt đầu bằng 0.")] string SoDienThoai,
    [EmailAddress(ErrorMessage = "Email không hợp lệ."), StringLength(100)] string? Email,
    [RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD gồm 12 chữ số.")] string? Cccd,
    [Required(ErrorMessage = "Chọn vai trò."), RegularExpression("^(NGUOI_DAN|LE_TAN_THU_NGAN|BAC_SI|DIEU_DUONG|QUAN_TRI_VIEN)$", ErrorMessage = "Vai trò không hợp lệ.")] string VaiTro,
    string? MaCoSo);

public record DatLaiMatKhauTaiKhoanRequest(
    [Required(ErrorMessage = "Nhập mật khẩu mới."), MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")] string MatKhauMoi);
