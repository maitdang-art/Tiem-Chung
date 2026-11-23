namespace TiemChung.Application.Dtos.TroChuyen.Responses;

/// <param name="TenNguoiDung">null với khách chưa đăng nhập.</param>
/// <param name="SoTinChuaDoc">Người dân: tin của AI/nhân viên chưa đọc. Nhân viên: tin của người dân chưa đọc.</param>
public record CuocTroChuyenResponse(
    string MaCuocTroChuyen,
    string CheDo,
    string TrangThai,
    string? MaHoSo,
    string? TenHoSo,
    string? TenNguoiDung,
    string? MaNhanVien,
    string? TenNhanVien,
    DateTime? ThoiGianChuyenNhanVien,
    DateTime NgayTao,
    DateTime NgayCapNhat,
    string? TinNhanCuoi,
    int SoTinChuaDoc);

public record TinNhanResponse(
    string MaTinNhan, string MaCuocTroChuyen, string LoaiNguoiGui, string? TenNguoiGui, string NoiDung, bool DaDoc, DateTime ThoiGianGui);

public record ChiTietCuocTroChuyenResponse(CuocTroChuyenResponse ThongTin, List<TinNhanResponse> TinNhan);

/// <param name="TraLoi">Câu trả lời của AI; null khi cuộc trò chuyện đã chuyển cho nhân viên.</param>
public record GuiTinNhanResponse(TinNhanResponse TinNhan, TinNhanResponse? TraLoi, CuocTroChuyenResponse CuocTroChuyen);
