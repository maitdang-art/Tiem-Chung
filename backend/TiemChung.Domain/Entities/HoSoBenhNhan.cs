namespace TiemChung.Domain.Entities;

/// <summary>Bảng HoSoBenhNhan (sinh tự động từ ERD – không sửa tay).</summary>
public partial class HoSoBenhNhan
{
    public string MaHoSo { get; set; } = null!;
    public string? MaTaiKhoan { get; set; }
    public string HoTen { get; set; } = null!;
    public DateOnly NgaySinh { get; set; }
    public string GioiTinh { get; set; } = null!;
    public string? SoDinhDanh { get; set; }
    public string? HoTenNguoiLienHe { get; set; }
    public string? SdtNguoiLienHe { get; set; }
    public string QuanHe { get; set; } = null!;
    public string? MaPhuongXa { get; set; }
    public string? DiaChi { get; set; }
    public string? TienSuBenh { get; set; }
    public string? DiUng { get; set; }
    public DateTime NgayTao { get; set; }
    public string? MaLienKet { get; set; }

    public TaiKhoan? TaiKhoan { get; set; }
    public PhuongXa? PhuongXa { get; set; }

    public ICollection<CuocTroChuyen> DsCuocTroChuyen { get; set; } = new List<CuocTroChuyen>();
    public ICollection<DanhSachDangKy> DsDanhSachDangKy { get; set; } = new List<DanhSachDangKy>();
    public ICollection<KetQuaGoiYLich> DsKetQuaGoiYLich { get; set; } = new List<KetQuaGoiYLich>();
    public ICollection<LichSuTiem> DsLichSuTiem { get; set; } = new List<LichSuTiem>();
    public ICollection<MoiTiem> DsMoiTiem { get; set; } = new List<MoiTiem>();
    public ICollection<PhieuDangKy> DsPhieuDangKy { get; set; } = new List<PhieuDangKy>();
}
