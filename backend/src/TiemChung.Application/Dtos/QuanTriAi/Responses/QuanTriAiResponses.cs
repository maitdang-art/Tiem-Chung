namespace TiemChung.Application.Dtos.QuanTriAi.Responses;

/// <param name="DuongDanFile">Đường dẫn tương đối, xem/tải tại "/{DuongDanFile}".</param>
public record TaiLieuAiResponse(
    string MaTaiLieu, string TenTaiLieu, string LoaiTaiLieu, string DuongDanFile, bool TrangThai, DateTime NgayTao, string TenNguoiTao);

public record CauHinhAiResponse(
    string MaCauHinh, string TenCauHinh, string MoHinhAi, string PromptHeThong, decimal NhietDo, bool DangSuDung,
    DateTime NgayCapNhat, string TenNguoiCapNhat);
