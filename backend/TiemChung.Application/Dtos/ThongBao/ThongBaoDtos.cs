using TiemChung.Application.Common.Models;

namespace TiemChung.Application.Dtos.ThongBao;

public class ThongBaoQuery : BaseQuery
{
    public bool? ChiChuaDoc { get; set; }
}

public record ThongBaoResponse(
    Guid MaThongBao, string TieuDe, string NoiDung, string LoaiThongBao, bool DaDoc, DateTime NgayTao,
    Guid? MaPhieu, Guid? MaDot);

/// <summary>Dữ liệu để module khác tạo thông báo.</summary>
public record TaoThongBaoRequest(
    Guid MaNguoiNhan, string TieuDe, string NoiDung, string LoaiThongBao, Guid? MaPhieu = null, Guid? MaDot = null);
