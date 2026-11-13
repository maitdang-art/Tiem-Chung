using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Dtos.TaiCoSo.Responses;

namespace TiemChung.Application.Dtos.QuanLyPhieu;

/// <summary>Bộ lọc danh sách phiếu của quản trị viên (Filter: số đơn / SĐT người đặt / tên người tiêm).</summary>
public class QuanLyPhieuQuery : BaseQuery
{
    public string? MaCoSo { get; set; }
    public string? TrangThai { get; set; }
    public string? TrangThaiThanhToan { get; set; }
    /// <summary>DICH_VU | TCMR</summary>
    public string? LoaiPhieu { get; set; }
    /// <summary>Lọc theo ngày hẹn.</summary>
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
}

public record PhieuQuanTriResponse(
    string MaPhieu, string SoDon, string LoaiPhieu, string HoTenNguoiTiem, string TenNguoiDat, string SdtNguoiDat,
    string TenCoSo, DateOnly NgayHen, decimal TongTien, decimal DaThu, decimal DaHoan, string TrangThai, string TrangThaiThanhToan,
    DateTime NgayTao);

/// <summary>Chi tiết phiếu cho quản trị: thông tin như màn hình tiếp nhận + cơ sở + toàn bộ giao dịch thanh toán.</summary>
public record PhieuQuanTriChiTietResponse(PhieuTaiCoSoResponse Phieu, string TenCoSo, List<ThanhToanResponse> DsThanhToan);

public record HuyPhieuQuanTriRequest([Required(ErrorMessage = "Nhập lý do hủy."), StringLength(500)] string LyDo);
