namespace TiemChung.Domain.Entities;

/// <summary>Bảng LichSuTiem (sinh tự động từ ERD – không sửa tay).</summary>
public partial class LichSuTiem
{
    public Guid MaLichSu { get; set; }
    public Guid MaHoSo { get; set; }
    public Guid MaChiTiet { get; set; }
    public Guid MaVaccine { get; set; }
    public Guid? MaLo { get; set; }
    public Guid? MaDieuDuong { get; set; }
    public Guid? MaCoSo { get; set; }
    public int MuiThu { get; set; }
    public DateTime NgayTiem { get; set; }
    public string? ViTriTiem { get; set; }
    public DateOnly? NgayHenMuiTiep { get; set; }
    public string TrangThai { get; set; } = null!;

    public HoSoBenhNhan HoSo { get; set; } = null!;
    public ChiTietPhieuDangKy ChiTiet { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
    public LoVaccine? Lo { get; set; }
    public TaiKhoan? DieuDuong { get; set; }
    public CoSoYTe? CoSo { get; set; }
}
