using TiemChung.Application.Common.Models;

namespace TiemChung.Application.Dtos.ThongBao;

public class ThongBaoQuery : BaseQuery
{
    public bool? ChiChuaDoc { get; set; }
}

public record ThongBaoResponse(
    string MaThongBao, string TieuDe, string NoiDung, string LoaiThongBao, bool DaDoc, DateTime NgayTao,
    string? MaPhieu, string? MaDot);

/// <summary>Dữ liệu để module khác tạo thông báo.</summary>
public record TaoThongBaoRequest(
    string MaNguoiNhan, string TieuDe, string NoiDung, string LoaiThongBao, string? MaPhieu = null, string? MaDot = null);
