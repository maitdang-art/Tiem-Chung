namespace TiemChung.Domain.Entities;

/// <summary>Bảng Vaccine (sinh tự động từ ERD – không sửa tay).</summary>
public partial class Vaccine
{
    public string MaVaccine { get; set; } = null!;
    public string MaHang { get; set; } = null!;
    public string MaChuongTrinh { get; set; } = null!;
    public string TenVaccine { get; set; } = null!;
    public string? NguonGoc { get; set; }
    public int? DoTuoiTu { get; set; }
    public int? DoTuoiDen { get; set; }
    public int SoMui { get; set; }
    public string DonViTinh { get; set; } = null!;
    public int SoLieuMoiDonVi { get; set; }
    public decimal LieuLuong { get; set; }
    public string DuongDung { get; set; } = null!;
    public decimal Gia { get; set; }
    public string? ChongChiDinh { get; set; }
    public string? MoTa { get; set; }
    public string? HinhAnh { get; set; }
    public bool TrangThai { get; set; }

    public HangSanXuat Hang { get; set; } = null!;
    public ChuongTrinhTiemChung ChuongTrinh { get; set; } = null!;

    public ICollection<ChiTietPhieuDangKy> DsChiTietPhieuDangKy { get; set; } = new List<ChiTietPhieuDangKy>();
    public ICollection<DanhSachDangKy> DsDanhSachDangKy { get; set; } = new List<DanhSachDangKy>();
    public ICollection<DotTiemVaccine> DsDotTiemVaccine { get; set; } = new List<DotTiemVaccine>();
    public ICollection<KetQuaGoiYLich> DsKetQuaGoiYLich { get; set; } = new List<KetQuaGoiYLich>();
    public ICollection<LichSuTiem> DsLichSuTiem { get; set; } = new List<LichSuTiem>();
    public ICollection<LichTiemChuongTrinh> DsLichTiemChuongTrinh { get; set; } = new List<LichTiemChuongTrinh>();
    public ICollection<LoVaccine> DsLoVaccine { get; set; } = new List<LoVaccine>();
    public ICollection<PhacDoTiem> DsPhacDoTiem { get; set; } = new List<PhacDoTiem>();
    public ICollection<VaccineNhomBenh> DsVaccineNhomBenh { get; set; } = new List<VaccineNhomBenh>();
    public ICollection<VaccineQuanTam> DsVaccineQuanTam { get; set; } = new List<VaccineQuanTam>();
}
