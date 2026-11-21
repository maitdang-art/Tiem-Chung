namespace TiemChung.Domain.Entities;

/// <summary>Bảng DotTiemChung (sinh tự động từ ERD – không sửa tay).</summary>
public partial class DotTiemChung
{
    public string MaDot { get; set; } = null!;
    public string MaChuongTrinh { get; set; } = null!;
    public string MaCoSo { get; set; } = null!;
    public string MaNguoiTao { get; set; } = null!;
    public string TenDot { get; set; } = null!;
    public DateOnly NgayBatDau { get; set; }
    public DateOnly NgayKetThuc { get; set; }
    public TimeOnly GioBatDau { get; set; }
    public TimeOnly GioKetThuc { get; set; }
    public int? DoTuoiTuThang { get; set; }
    public int? DoTuoiDenThang { get; set; }
    public int SoLuongToiDa { get; set; }
    public string TrangThai { get; set; } = null!;

    public ChuongTrinhTiemChung ChuongTrinh { get; set; } = null!;
    public CoSoYTe CoSo { get; set; } = null!;
    public TaiKhoan NguoiTao { get; set; } = null!;

    public ICollection<DotTiemPhuongXa> DsDotTiemPhuongXa { get; set; } = new List<DotTiemPhuongXa>();
    public ICollection<DotTiemVaccine> DsDotTiemVaccine { get; set; } = new List<DotTiemVaccine>();
    public ICollection<MoiTiem> DsMoiTiem { get; set; } = new List<MoiTiem>();
    public ICollection<PhieuDangKy> DsPhieuDangKy { get; set; } = new List<PhieuDangKy>();
    public ICollection<ThongBao> DsThongBao { get; set; } = new List<ThongBao>();
}
