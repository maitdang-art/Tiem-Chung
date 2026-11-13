using System.ComponentModel.DataAnnotations;
using TiemChung.Application.Common.Models;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Dtos.TroChuyen.Requests;

/// <summary>Bắt đầu cuộc trò chuyện; người dân đã đăng nhập có thể gắn một hồ sơ của mình để AI tra lịch tiêm.</summary>
public record TaoCuocTroChuyenRequest(string? MaHoSo);

public record DoiHoSoTroChuyenRequest(string? MaHoSo);

public record GuiTinNhanRequest(
    [Required(ErrorMessage = "Nhập nội dung tin nhắn."),
     StringLength(GioiHanChat.DoDaiTinNhan, ErrorMessage = "Tin nhắn tối đa 1000 ký tự.")] string NoiDung);

/// <summary>Danh sách cuộc trò chuyện cho nhân viên tư vấn. Không truyền trạng thái = đang chờ + đang hỗ trợ.</summary>
public class CuocTroChuyenQuery : BaseQuery
{
    [RegularExpression("^(CHO_NHAN_VIEN|DANG_HO_TRO|DA_DONG)$", ErrorMessage = "Trạng thái không hợp lệ.")]
    public string? TrangThai { get; set; }

    /// <summary>Chỉ các cuộc trò chuyện do tôi phụ trách.</summary>
    public bool? CuaToi { get; set; }
}
