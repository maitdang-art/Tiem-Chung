using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;

namespace TiemChung.Application.Dtos.DatLich.Requests;

/// <summary>Thêm một vaccine dịch vụ vào danh sách đăng ký tiêm (giỏ) của một hồ sơ.</summary>
public record ThemVaoGioRequest(
    [Required(ErrorMessage = "Chọn người tiêm.")] string MaHoSo,
    [Required(ErrorMessage = "Chọn vaccine.")] string MaVaccine);

/// <summary>Đặt lịch cho các vaccine (lấy từ giỏ) của một hồ sơ vào một khung giờ; cơ sở là cơ sở của khung giờ.</summary>
public record DatLichRequest(
    [Required(ErrorMessage = "Chọn người tiêm.")] string MaHoSo,
    [Required, MinLength(1, ErrorMessage = "Chọn ít nhất một vaccine.")] List<string> DsMaVaccine,
    [Required(ErrorMessage = "Chọn khung giờ.")] string MaKhungGio);

/// <summary>Khoảng ngày xem khung giờ; bỏ trống = từ hôm nay, 14 ngày (khung hôm nay đã kết thúc không hiện).</summary>
public class KhungGioTrongQuery
{
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
}

public class PhieuCuaToiQuery : BaseQuery
{
    public string? TrangThai { get; set; }
    public string? MaHoSo { get; set; }
}

public record HuyPhieuRequest([Required(ErrorMessage = "Nhập lý do hủy."), StringLength(500)] string LyDo);

/// <summary>Toàn bộ tham số trên URL trang kết quả mà cổng thanh toán chuyển về (vnp_*).</summary>
public record XacNhanThanhToanRequest([Required] Dictionary<string, string> ThamSo);

/// <summary>Người dân chọn khung giờ hẹn mới cho phiếu dịch vụ chưa được duyệt.</summary>
public record DoiLichHenRequest([Required(ErrorMessage = "Chọn khung giờ mới.")] string MaKhungGio);
