namespace TiemChung.Domain.Entities;

/// <summary>Bảng CoSoYTe (sinh tự động từ ERD – không sửa tay).</summary>
public partial class CoSoYTe
{
    public string MaCoSo { get; set; } = null!;
    public string TenCoSo { get; set; } = null!;
    public string DiaChi { get; set; } = null!;
    public string MaPhuongXa { get; set; } = null!;
    public string? SoDienThoai { get; set; }
    public string? GioLamViec { get; set; }
    public bool TrangThai { get; set; }

    public PhuongXa PhuongXa { get; set; } = null!;

    public ICollection<DotTiemChung> DsDotTiemChung { get; set; } = new List<DotTiemChung>();
    public ICollection<KhungGio> DsKhungGio { get; set; } = new List<KhungGio>();
    public ICollection<LichSuTiem> DsLichSuTiem { get; set; } = new List<LichSuTiem>();
    public ICollection<LoVaccine> DsLoVaccine { get; set; } = new List<LoVaccine>();
    public ICollection<PhieuDangKy> DsPhieuDangKy { get; set; } = new List<PhieuDangKy>();
    public ICollection<TaiKhoan> DsTaiKhoan { get; set; } = new List<TaiKhoan>();
}
