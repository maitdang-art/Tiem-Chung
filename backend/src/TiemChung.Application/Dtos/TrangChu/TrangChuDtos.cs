namespace TiemChung.Application.Dtos.TrangChu;

/// <summary>Số liệu công khai cho trang chủ.</summary>
public record TrangChuResponse(
    int SoCoSo, int SoVaccine, int SoNhomBenh, int SoMuiDaTiem, int SoNguoiDan, List<CoSoCongKhaiResponse> DsCoSo);

/// <summary>Cơ sở y tế đang hoạt động (thông tin liên hệ công khai).</summary>
public record CoSoCongKhaiResponse(
    string MaCoSo, string TenCoSo, string DiaChi, string MaPhuongXa, string TenPhuongXa, string? SoDienThoai, string? GioLamViec, bool LaTramYTe);
