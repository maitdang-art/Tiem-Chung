using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.DanhMuc.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Danh mục dùng chung: nhóm bệnh, hãng sản xuất (quản trị viên thêm/sửa/xóa) và chương trình tiêm chủng.</summary>
public interface IDanhMucService
{
    Task<List<NhomBenhResponse>> LayNhomBenhAsync(CancellationToken ct = default);
    Task<List<HangSanXuatResponse>> LayHangSanXuatAsync(CancellationToken ct = default);

    /// <summary>Các chương trình đang áp dụng (TCMR, dịch vụ).</summary>
    Task<List<ChuongTrinhResponse>> LayChuongTrinhAsync(CancellationToken ct = default);

    Task<string> TaoHangAsync(LuuHangSanXuatRequest request, CancellationToken ct = default);
    Task CapNhatHangAsync(string maHang, LuuHangSanXuatRequest request, CancellationToken ct = default);

    /// <summary>Báo 409 nếu còn vaccine thuộc hãng.</summary>
    Task XoaHangAsync(string maHang, CancellationToken ct = default);

    Task<string> TaoNhomBenhAsync(LuuNhomBenhRequest request, CancellationToken ct = default);
    Task CapNhatNhomBenhAsync(string maNhomBenh, LuuNhomBenhRequest request, CancellationToken ct = default);

    /// <summary>Báo 409 nếu nhóm bệnh đang gắn với vaccine.</summary>
    Task XoaNhomBenhAsync(string maNhomBenh, CancellationToken ct = default);
}
