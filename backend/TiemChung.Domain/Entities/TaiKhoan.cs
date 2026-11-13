namespace TiemChung.Domain.Entities;

/// <summary>Bảng TaiKhoan (sinh tự động từ ERD – không sửa tay).</summary>
public partial class TaiKhoan
{
    public string MaTaiKhoan { get; set; } = null!;
    public string MaVaiTro { get; set; } = null!;
    public string? MaCoSo { get; set; }
    public string HoTen { get; set; } = null!;
    public string SoDienThoai { get; set; } = null!;
    public string? Email { get; set; }
    public string? Cccd { get; set; }
    public string MatKhau { get; set; } = null!;
    public string? AnhDaiDien { get; set; }
    public string TrangThai { get; set; } = null!;
    public DateTime NgayTao { get; set; }

    public VaiTro VaiTro { get; set; } = null!;
    public CoSoYTe? CoSo { get; set; }

    public ICollection<CauHinhAi> DsCauHinhAi { get; set; } = new List<CauHinhAi>();
    public ICollection<DanhSachDangKy> DsDanhSachDangKy { get; set; } = new List<DanhSachDangKy>();
    public ICollection<DotTiemChung> DsDotTiemChung { get; set; } = new List<DotTiemChung>();
    public ICollection<HoSoBenhNhan> DsHoSoBenhNhan { get; set; } = new List<HoSoBenhNhan>();
    public ICollection<HoaDon> DsHoaDon { get; set; } = new List<HoaDon>();
    public ICollection<KhamSangLoc> DsKhamSangLoc { get; set; } = new List<KhamSangLoc>();
    public ICollection<LichSuTiem> DsLichSuTiem { get; set; } = new List<LichSuTiem>();
    public ICollection<RefreshToken> DsRefreshToken { get; set; } = new List<RefreshToken>();
    public ICollection<TaiLieuAi> DsTaiLieuAi { get; set; } = new List<TaiLieuAi>();
    public ICollection<ThanhToan> DsThanhToan { get; set; } = new List<ThanhToan>();
    public ICollection<TheoDoiSauTiem> DsTheoDoiSauTiem { get; set; } = new List<TheoDoiSauTiem>();
    public ICollection<ThongBao> DsThongBao { get; set; } = new List<ThongBao>();
    public ICollection<TinNhan> DsTinNhan { get; set; } = new List<TinNhan>();
    public ICollection<VaccineQuanTam> DsVaccineQuanTam { get; set; } = new List<VaccineQuanTam>();
    public ICollection<XacThucOtp> DsXacThucOtp { get; set; } = new List<XacThucOtp>();
}
