namespace TiemChung.Domain.Entities;

/// <summary>Bảng PhieuDangKy (sinh tự động từ ERD – không sửa tay).</summary>
public partial class PhieuDangKy
{
    public string MaPhieu { get; set; } = null!;
    public string MaTaiKhoan { get; set; } = null!;
    public string MaHoSo { get; set; } = null!;
    public string MaCoSo { get; set; } = null!;
    public string? MaKhungGio { get; set; }
    public string? MaDot { get; set; }
    public string? MaNguoiDuyet { get; set; }
    public string SoDon { get; set; } = null!;
    public decimal TongTien { get; set; }
    public string TrangThai { get; set; } = null!;
    public string TrangThaiThanhToan { get; set; } = null!;
    public string? LyDo { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public TaiKhoan TaiKhoan { get; set; } = null!;
    public HoSoBenhNhan HoSo { get; set; } = null!;
    public CoSoYTe CoSo { get; set; } = null!;
    public KhungGio? KhungGio { get; set; }
    public DotTiemChung? Dot { get; set; }
    public TaiKhoan? NguoiDuyet { get; set; }

    public ICollection<ChiTietPhieuDangKy> DsChiTietPhieuDangKy { get; set; } = new List<ChiTietPhieuDangKy>();
    public ICollection<KhamSangLoc> DsKhamSangLoc { get; set; } = new List<KhamSangLoc>();
    public ICollection<ThanhToan> DsThanhToan { get; set; } = new List<ThanhToan>();
    public ICollection<ThongBao> DsThongBao { get; set; } = new List<ThongBao>();
}
