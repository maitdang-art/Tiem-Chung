namespace TiemChung.Domain.Entities;

/// <summary>Bảng CuocTroChuyen (sinh tự động từ ERD – không sửa tay).</summary>
public partial class CuocTroChuyen
{
    public Guid MaCuocTroChuyen { get; set; }
    public Guid? MaTaiKhoan { get; set; }
    public Guid? MaHoSo { get; set; }
    public Guid? MaNhanVien { get; set; }
    public string? MaPhienKhach { get; set; }
    public string CheDo { get; set; } = null!;
    public string TrangThai { get; set; } = null!;
    public DateTime? ThoiGianChuyenNhanVien { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public TaiKhoan? TaiKhoan { get; set; }
    public HoSoBenhNhan? HoSo { get; set; }
    public TaiKhoan? NhanVien { get; set; }

    public ICollection<KetQuaGoiYLich> DsKetQuaGoiYLich { get; set; } = new List<KetQuaGoiYLich>();
    public ICollection<TinNhan> DsTinNhan { get; set; } = new List<TinNhan>();
}
