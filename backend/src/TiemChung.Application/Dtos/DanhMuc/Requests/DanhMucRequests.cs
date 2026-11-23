using System.ComponentModel.DataAnnotations;

namespace TiemChung.Application.Dtos.DanhMuc.Requests;

/// <summary>Bật/tắt trạng thái hoạt động (vaccine, cơ sở y tế).</summary>
public record DoiTrangThaiRequest(bool TrangThai);

public record LuuHangSanXuatRequest(
    [Required(ErrorMessage = "Nhập tên hãng."), StringLength(200)] string TenHang,
    [StringLength(100)] string? QuocGia);

public record LuuNhomBenhRequest(
    [Required(ErrorMessage = "Nhập tên nhóm bệnh."), StringLength(200)] string TenNhomBenh,
    string? MoTa);

public record LuuCoSoRequest(
    [Required(ErrorMessage = "Nhập tên cơ sở."), StringLength(200)] string TenCoSo,
    [Required(ErrorMessage = "Nhập địa chỉ."), StringLength(255)] string DiaChi,
    [Required(ErrorMessage = "Chọn phường/xã."), StringLength(10)] string MaPhuongXa,
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại gồm 10–11 số, bắt đầu bằng 0.")] string? SoDienThoai,
    [StringLength(100)] string? GioLamViec);

/// <summary>Khung giờ của một cơ sở trong khoảng ngày (mặc định 7 ngày từ hôm nay).</summary>
public class KhungGioQuery
{
    [Required(ErrorMessage = "Chọn cơ sở y tế.")]
    public string MaCoSo { get; set; } = string.Empty;

    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
}

public record TaoKhungGioRequest(
    [Required(ErrorMessage = "Chọn cơ sở y tế.")] string MaCoSo,
    [Required(ErrorMessage = "Chọn ngày.")] DateOnly Ngay,
    [Required(ErrorMessage = "Chọn giờ bắt đầu.")] TimeOnly GioBatDau,
    [Required(ErrorMessage = "Chọn giờ kết thúc.")] TimeOnly GioKetThuc,
    [Range(1, 1000, ErrorMessage = "Sức chứa từ 1 đến 1000 người.")] int SoLuongToiDa);

/// <summary>
/// Sinh khung giờ cho mọi ngày trong khoảng: mỗi giờ bắt đầu tạo 1 khung kéo dài ThoiLuongPhut.
/// DsThu (0 = Chủ nhật … 6 = Thứ 7) để trống nghĩa là mọi ngày. Khung trùng giờ với khung đã có được bỏ qua.
/// </summary>
public record SinhKhungGioRequest(
    [Required(ErrorMessage = "Chọn cơ sở y tế.")] string MaCoSo,
    [Required(ErrorMessage = "Chọn ngày bắt đầu.")] DateOnly TuNgay,
    [Required(ErrorMessage = "Chọn ngày kết thúc.")] DateOnly DenNgay,
    [Required, MinLength(1, ErrorMessage = "Chọn ít nhất một giờ bắt đầu.")] List<TimeOnly> DsGioBatDau,
    [Range(10, 480, ErrorMessage = "Thời lượng từ 10 đến 480 phút.")] int ThoiLuongPhut,
    [Range(1, 1000, ErrorMessage = "Sức chứa từ 1 đến 1000 người.")] int SoLuongToiDa,
    List<int>? DsThu);

public record CapNhatKhungGioRequest([Range(1, 1000, ErrorMessage = "Sức chứa từ 1 đến 1000 người.")] int SoLuongToiDa);
