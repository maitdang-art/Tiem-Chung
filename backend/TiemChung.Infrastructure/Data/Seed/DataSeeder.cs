using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TiemChung.Application.Common.Utilities;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Infrastructure.Data.Seed;

/// <summary>
/// Dữ liệu nền để chạy thử và demo. Chỉ chạy khi CSDL còn trống (chưa có vai trò nào).
/// Mật khẩu mọi tài khoản mẫu lấy từ cấu hình <c>Seed:MatKhauMacDinh</c>.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db, IConfiguration config, CancellationToken ct = default)
    {
        if (await db.VaiTro.AnyAsync(ct)) return;

        var matKhau = BCrypt.Net.BCrypt.HashPassword(config["Seed:MatKhauMacDinh"]
            ?? throw new InvalidOperationException("Thiếu cấu hình Seed:MatKhauMacDinh"));

        var vaiTro = SeedVaiTro(db);
        var (tcmr, dichVu) = SeedChuongTrinh(db);
        db.PhuongXa.AddRange(DanhMucPhuongXa.DaNang.Select(p => new PhuongXa { MaPhuongXa = p.Ma, TenPhuongXa = p.Ten, Loai = p.Loai }));
        var coSo = SeedCoSo(db);
        var tk = SeedTaiKhoan(db, vaiTro, coSo.TrungTam, coSo.Tram, matKhau);
        SeedNhanVienCacCoSoKhac(db, vaiTro, coSo, matKhau);
        var vaccine = SeedVaccine(db, tcmr, dichVu);
        SeedLichTcmr(db, tcmr, vaccine);
        SeedKho(db, vaccine, coSo);
        foreach (var trungTam in coSo.DsTrungTam) SeedKhungGio(db, trungTam);
        SeedDotTcmr(db, tcmr, coSo.DsTram, vaccine, tk.QuanTri);
        SeedHoSoMau(db, tk.NguoiDan);
        SeedCauHinhAi(db, tk.QuanTri);
        await db.SaveChangesAsync(ct);
    }

    private static Dictionary<string, VaiTro> SeedVaiTro(AppDbContext db)
    {
        var ds = new Dictionary<string, VaiTro>
        {
            [VaiTros.NguoiDan] = new() { TenVaiTro = VaiTros.NguoiDan, MoTa = "Người dân đăng ký tiêm cho bản thân và người thân" },
            [VaiTros.LeTanThuNgan] = new() { TenVaiTro = VaiTros.LeTanThuNgan, MoTa = "Tiếp đón, check-in, duyệt phiếu, thu tiền tại quầy, tư vấn chat" },
            [VaiTros.BacSi] = new() { TenVaiTro = VaiTros.BacSi, MoTa = "Khám sàng lọc, chỉ định tiêm" },
            [VaiTros.DieuDuong] = new() { TenVaiTro = VaiTros.DieuDuong, MoTa = "Thực hiện tiêm, theo dõi sau tiêm" },
            [VaiTros.QuanTriVien] = new() { TenVaiTro = VaiTros.QuanTriVien, MoTa = "Quản lý toàn hệ thống" },
        };
        db.VaiTro.AddRange(ds.Values);
        return ds;
    }

    private static (ChuongTrinhTiemChung Tcmr, ChuongTrinhTiemChung DichVu) SeedChuongTrinh(AppDbContext db)
    {
        var tcmr = new ChuongTrinhTiemChung
        {
            TenChuongTrinh = "Tiêm chủng mở rộng", LoaiChuongTrinh = LoaiChuongTrinh.Tcmr, MienPhi = true,
            DoTuoiTuThang = 0, DoTuoiDenThang = 72, CoQuanBanHanh = "Bộ Y tế", TrangThai = true,
            MoTa = "Nhà nước tổ chức tiêm miễn phí các vắc xin bắt buộc cho trẻ em và phụ nữ có thai "
                   + "(Nghị định 13/2024/NĐ-CP). Tiêm theo đợt, lịch cố định tại trạm y tế phường.",
        };
        var dichVu = new ChuongTrinhTiemChung
        {
            TenChuongTrinh = "Tiêm chủng dịch vụ", LoaiChuongTrinh = LoaiChuongTrinh.DichVu, MienPhi = false, TrangThai = true,
            MoTa = "Người dân tự chọn vắc xin, cơ sở và khung giờ; có thu phí.",
        };
        db.ChuongTrinhTiemChung.AddRange(tcmr, dichVu);
        return (tcmr, dichVu);
    }

    private record CoSoMau(CoSoYTe TrungTam, CoSoYTe Tram, List<CoSoYTe> DsTrungTam, List<CoSoYTe> DsTram);

    /// <summary>Cơ sở mẫu: trung tâm tiêm dịch vụ và trạm y tế phường tổ chức tiêm chủng mở rộng (địa chỉ minh họa).</summary>
    private static CoSoMau SeedCoSo(AppDbContext db)
    {
        CoSoYTe Tao(string ten, string diaChi, string maPhuongXa, string sdt, string gio) => new()
        {
            TenCoSo = $"{ten} (mẫu)", DiaChi = diaChi, MaPhuongXa = maPhuongXa, SoDienThoai = sdt, GioLamViec = gio, TrangThai = true,
        };
        const string gioTrungTam = "7h30–17h00, Thứ 2 – Chủ nhật";
        const string gioTram = "7h00–11h00; tiêm chủng mở rộng theo đợt hằng tháng";

        var dsTrungTam = new List<CoSoYTe>
        {
            Tao("Trung tâm Tiêm chủng Hải Châu", "123 Lê Duẩn, phường Hải Châu, Đà Nẵng", DanhMucPhuongXa.HaiChau, "02363000001", gioTrungTam),
            Tao("Trung tâm Tiêm chủng Hòa Khánh", "10 Âu Cơ, phường Hòa Khánh, Đà Nẵng", DanhMucPhuongXa.HoaKhanh, "02363000003", "7h30–17h00, Thứ 2 – Thứ 7"),
            Tao("Trung tâm Tiêm chủng Sơn Trà", "88 Ngô Quyền, phường An Hải, Đà Nẵng", DanhMucPhuongXa.AnHai, "02363000004", gioTrungTam),
            Tao("Trung tâm Tiêm chủng Cẩm Lệ", "25 Ông Ích Đường, phường Cẩm Lệ, Đà Nẵng", DanhMucPhuongXa.CamLe, "02363000005", gioTrungTam),
            Tao("Trung tâm Tiêm chủng Ngũ Hành Sơn", "150 Lê Văn Hiến, phường Ngũ Hành Sơn, Đà Nẵng", DanhMucPhuongXa.NguHanhSon, "02363000006", "7h30–17h00, Thứ 2 – Thứ 7"),
        };
        var dsTram = new List<CoSoYTe>
        {
            Tao("Trạm Y tế phường Thanh Khê", "45 Hà Huy Tập, phường Thanh Khê, Đà Nẵng", DanhMucPhuongXa.ThanhKhe, "02363000002", gioTram),
            Tao("Trạm Y tế phường Hải Châu", "12 Trần Quốc Toản, phường Hải Châu, Đà Nẵng", DanhMucPhuongXa.HaiChau, "02363000007", gioTram),
            Tao("Trạm Y tế phường An Khê", "30 Trường Chinh, phường An Khê, Đà Nẵng", DanhMucPhuongXa.AnKhe, "02363000008", gioTram),
            Tao("Trạm Y tế phường Hòa Cường", "70 Núi Thành, phường Hòa Cường, Đà Nẵng", DanhMucPhuongXa.HoaCuong, "02363000009", gioTram),
        };
        db.CoSoYTe.AddRange(dsTrungTam);
        db.CoSoYTe.AddRange(dsTram);
        return new CoSoMau(dsTrungTam[0], dsTram[0], dsTrungTam, dsTram);
    }

    private record TaiKhoanMau(TaiKhoan QuanTri, TaiKhoan NguoiDan);

    private static TaiKhoanMau SeedTaiKhoan(
        AppDbContext db, Dictionary<string, VaiTro> vaiTro, CoSoYTe trungTam, CoSoYTe tram, string matKhau)
    {
        TaiKhoan Tao(string vt, string ten, string sdt, string email, CoSoYTe? coSo) => new()
        {
            VaiTro = vaiTro[vt], CoSo = coSo, HoTen = ten, SoDienThoai = sdt, Email = email, MatKhau = matKhau,
            TrangThai = TrangThaiTaiKhoan.HoatDong, NgayTao = DateTime.UtcNow,
        };

        var quanTri = Tao(VaiTros.QuanTriVien, "Quản trị viên", "0900000001", "admin@tiemchung.local", null);
        var nguoiDan = Tao(VaiTros.NguoiDan, "Nguyễn Thị Lan", "0900000005", "lan@tiemchung.local", null);
        db.TaiKhoan.AddRange(
            quanTri, nguoiDan,
            Tao(VaiTros.LeTanThuNgan, "Lễ tân Hải Châu", "0900000002", "letan@tiemchung.local", trungTam),
            Tao(VaiTros.BacSi, "BS. Trần Văn Minh", "0900000003", "bacsi@tiemchung.local", trungTam),
            Tao(VaiTros.DieuDuong, "ĐD. Lê Thị Hoa", "0900000004", "dieuduong@tiemchung.local", trungTam),
            Tao(VaiTros.LeTanThuNgan, "Lễ tân Thanh Khê", "0900000012", "letan.tk@tiemchung.local", tram),
            Tao(VaiTros.BacSi, "BS. Phạm Quốc Bảo", "0900000013", "bacsi.tk@tiemchung.local", tram),
            Tao(VaiTros.DieuDuong, "ĐD. Võ Thị Mai", "0900000014", "dieuduong.tk@tiemchung.local", tram));
        return new TaiKhoanMau(quanTri, nguoiDan);
    }

    /// <summary>
    /// Mỗi cơ sở còn lại có đủ lễ tân, bác sĩ, điều dưỡng để phiếu đặt ở đâu cũng có người tiếp nhận.
    /// SĐT 09000001xx (lễ tân), 09000002xx (bác sĩ), 09000003xx (điều dưỡng), xx = thứ tự cơ sở.
    /// </summary>
    private static void SeedNhanVienCacCoSoKhac(AppDbContext db, Dictionary<string, VaiTro> vaiTro, CoSoMau coSo, string matKhau)
    {
        var khac = coSo.DsTrungTam.Concat(coSo.DsTram).Where(c => c != coSo.TrungTam && c != coSo.Tram).ToList();
        foreach (var (cs, i) in khac.Select((c, i) => (c, i + 1)))
        {
            var ten = cs.TenCoSo.Replace(" (mẫu)", "").Replace("Trung tâm Tiêm chủng ", "").Replace("Trạm Y tế phường ", "Trạm ");
            foreach (var (vt, nhom, tenVt) in new[]
                     {
                         (VaiTros.LeTanThuNgan, 1, "Lễ tân"), (VaiTros.BacSi, 2, "BS."), (VaiTros.DieuDuong, 3, "ĐD."),
                     })
                db.TaiKhoan.Add(new TaiKhoan
                {
                    VaiTro = vaiTro[vt], CoSo = cs, HoTen = $"{tenVt} {ten}", SoDienThoai = $"0900000{nhom}{i:D2}",
                    Email = $"nv{nhom}{i:D2}@tiemchung.local", MatKhau = matKhau, TrangThai = TrangThaiTaiKhoan.HoatDong,
                    NgayTao = DateTime.UtcNow,
                });
        }
    }

    private static Dictionary<string, Vaccine> SeedVaccine(AppDbContext db, ChuongTrinhTiemChung tcmr, ChuongTrinhTiemChung dichVu)
    {
        var hang = DanhMucMau.HangSanXuat.ToDictionary(h => h.Ten, h => new HangSanXuat { TenHang = h.Ten, QuocGia = h.QuocGia });
        var benh = DanhMucMau.NhomBenh.ToDictionary(b => b.Ten, b => new NhomBenh { TenNhomBenh = b.Ten, MoTa = b.MoTa });
        db.HangSanXuat.AddRange(hang.Values);
        db.NhomBenh.AddRange(benh.Values);

        var ds = new Dictionary<string, Vaccine>();
        foreach (var m in DanhMucMau.Vaccine)
        {
            var dg = DongGoi(m.Ten, m.Tcmr);
            var v = new Vaccine
            {
                Hang = hang[m.Hang], ChuongTrinh = m.Tcmr ? tcmr : dichVu, TenVaccine = m.Ten, NguonGoc = m.NguonGoc,
                DonViTinh = dg.DonVi, SoLieuMoiDonVi = dg.SoLieu, LieuLuong = dg.LieuLuong, DuongDung = dg.DuongDung,
                DoTuoiTu = m.TuoiTuThang, DoTuoiDen = m.TuoiDenThang, SoMui = m.PhacDo.Length, Gia = m.Gia,
                ChongChiDinh = m.ChongChiDinh, MoTa = m.MoTa, TrangThai = true,
            };
            db.Vaccine.Add(v);
            db.VaccineNhomBenh.AddRange(m.Benh.Select(b => new VaccineNhomBenh { Vaccine = v, NhomBenh = benh[b] }));
            db.PhacDoTiem.AddRange(m.PhacDo.Select(p => new PhacDoTiem
            {
                Vaccine = v, MuiThu = p.MuiThu, KhoangCachNgay = p.KhoangCachNgay, DoTuoiToiThieu = p.TuoiToiThieuThang, GhiChu = p.GhiChu,
            }));
            ds[m.Ten] = v;
        }
        return ds;
    }

    private static void SeedLichTcmr(AppDbContext db, ChuongTrinhTiemChung tcmr, Dictionary<string, Vaccine> vaccine) =>
        db.LichTiemChuongTrinh.AddRange(DanhMucMau.LichTiemChuongTrinh.Select(l => new LichTiemChuongTrinh
        {
            ChuongTrinh = tcmr, Vaccine = vaccine[l.Vaccine], MuiThu = l.MuiThu, DoTuoiThang = l.TuoiThang, BatBuoc = true, GhiChu = l.GhiChu,
        }));

    /// <summary>
    /// Mỗi trung tâm có lô vaccine dịch vụ, mỗi trạm y tế có lô vaccine TCMR.
    /// Cùng một vaccine dùng chung số lô ở mọi cơ sở – đúng thực tế một mẻ sản xuất được phân phối cho nhiều nơi.
    /// </summary>
    private static void SeedKho(AppDbContext db, Dictionary<string, Vaccine> vaccine, CoSoMau coSo)
    {
        var homNay = GioVietNam.Today;
        var stt = 0;
        foreach (var m in DanhMucMau.Vaccine)
        {
            stt++;
            var dg = DongGoi(m.Ten, m.Tcmr);
            var soDonVi = m.Tcmr ? 20 : 100;
            foreach (var noi in m.Tcmr ? coSo.DsTram : coSo.DsTrungTam)
                db.LoVaccine.Add(new LoVaccine
                {
                    Vaccine = vaccine[m.Ten], CoSo = noi, SoLo = $"LOT{homNay.AddMonths(-3):yyMM}{stt:D3}",
                    NgaySanXuat = homNay.AddMonths(-3), HanSuDung = homNay.AddMonths(15), NgayNhap = homNay.AddDays(-10),
                    NguonCap = m.Tcmr ? NguonCap.NhaNuocCap : NguonCap.Mua,
                    DonViTinh = dg.DonVi, SoLieuMoiDonVi = dg.SoLieu,
                    SoLuongNhap = soDonVi * dg.SoLieu, SoLuongTon = soDonVi * dg.SoLieu, SoLieuHuy = 0,
                });
        }
    }

    private record QuyCachMau(string DonVi, int SoLieu, decimal LieuLuong, string DuongDung);

    /// <summary>Quy cách đóng gói, liều lượng và đường dùng mẫu theo từng vaccine (gần đúng với sản phẩm thực tế).</summary>
    private static QuyCachMau DongGoi(string ten, bool tcmr) => ten switch
    {
        _ when ten.Contains("bOPV") => new(DonViTinh.Lo, 20, 0.1m, DuongDung.Uong),
        _ when ten.StartsWith("Rotateq") => new(DonViTinh.Tuyp, 1, 2m, DuongDung.Uong),
        _ when ten.StartsWith("Rotarix") => new(DonViTinh.Tuyp, 1, 1.5m, DuongDung.Uong),
        _ when ten.StartsWith("BCG") => new(DonViTinh.Lo, 20, 0.1m, DuongDung.TiemTrongDa),
        _ when ten.Contains("Sởi") || ten.StartsWith("MMR") || ten.StartsWith("Varivax") || ten.StartsWith("Imojev")
               || ten.Contains("Jevax") => new(DonViTinh.Lo, tcmr ? 10 : 1, 0.5m, DuongDung.TiemDuoiDa),
        _ when ten.StartsWith("Engerix-B người lớn") => new(DonViTinh.BomTiem, 1, 1m, DuongDung.TiemBap),
        _ when ten.Contains("Gene-HBvax") => new(DonViTinh.Lo, 1, 0.5m, DuongDung.TiemBap),
        _ when tcmr => new(DonViTinh.Lo, 10, 0.5m, DuongDung.TiemBap),
        _ when ten.StartsWith("Havax") || ten.StartsWith("Verorab") => new(DonViTinh.Lo, 1, 0.5m, DuongDung.TiemBap),
        _ => new(DonViTinh.BomTiem, 1, 0.5m, DuongDung.TiemBap),
    };

    /// <summary>Khung giờ hôm nay + 14 ngày tới tại trung tâm dịch vụ: mỗi giờ 1 ca, tối đa 10 người.</summary>
    private static void SeedKhungGio(AppDbContext db, CoSoYTe trungTam)
    {
        int[] gioBatDau = [7, 8, 9, 10, 13, 14, 15, 16];
        for (var i = 0; i <= 14; i++)
        {
            var ngay = GioVietNam.Today.AddDays(i);
            db.KhungGio.AddRange(gioBatDau.Select(h => new KhungGio
            {
                CoSo = trungTam, Ngay = ngay, GioBatDau = new TimeOnly(h, h == 7 ? 30 : 0), GioKetThuc = new TimeOnly(h + 1, 0),
                SoLuongToiDa = 10, SoLuongDaDat = 0,
            }));
        }
    }

    /// <summary>Mỗi trạm y tế có 1 đợt TCMR sắp diễn ra, cách nhau 1 tuần (trạm đầu tiên: sau 7 ngày).</summary>
    private static void SeedDotTcmr(
        AppDbContext db, ChuongTrinhTiemChung tcmr, List<CoSoYTe> dsTram, Dictionary<string, Vaccine> vaccine, TaiKhoan quanTri)
    {
        string[] trongDot =
        [
            "Vắc xin 5 trong 1 DPT-VGB-Hib (TCMR)", "Vắc xin bại liệt uống bOPV", "Vắc xin bại liệt tiêm IPV",
            "Vắc xin Sởi (MVVAC)", "Vắc xin Sởi – Rubella (MRVAC)", "Vắc xin DPT nhắc lại", "Viêm não Nhật Bản (Jevax)",
        ];
        foreach (var (tram, i) in dsTram.Select((t, i) => (t, i)))
        {
            var ngay = GioVietNam.Today.AddDays(7 + 7 * i);
            var dot = new DotTiemChung
            {
                ChuongTrinh = tcmr, CoSo = tram, NguoiTao = quanTri,
                TenDot = $"Tiêm chủng mở rộng tháng {ngay:MM/yyyy} – {tram.TenCoSo.Replace(" (mẫu)", "")}",
                NgayBatDau = ngay, NgayKetThuc = i % 2 == 0 ? ngay : ngay.AddDays(1),
                GioBatDau = new TimeOnly(7, 30), GioKetThuc = new TimeOnly(11, 0),
                DoTuoiTuThang = 0, DoTuoiDenThang = 72, SoLuongToiDa = 80, TrangThai = TrangThaiDot.SapDienRa,
            };
            db.DotTiemChung.Add(dot);
            db.DotTiemVaccine.AddRange(trongDot.Select(t => new DotTiemVaccine { Dot = dot, Vaccine = vaccine[t], SoLuongCap = 100 }));
            // Đợt của trạm: mời trẻ thuộc đúng phường/xã của trạm
            db.DotTiemPhuongXa.Add(new DotTiemPhuongXa { Dot = dot, MaPhuongXa = tram.MaPhuongXa });
        }
    }

    /// <summary>Gia đình chị Lan: bản thân, bé An (vừa đủ 2 tháng – đến lịch TCMR mũi đầu), bé Bình (4 tuổi).</summary>
    private static void SeedHoSoMau(AppDbContext db, TaiKhoan nguoiDan)
    {
        var homNay = GioVietNam.Today;
        HoSoBenhNhan Tao(string ten, DateOnly sinh, string gioi, string quanHe) => new()
        {
            TaiKhoan = nguoiDan, HoTen = ten, NgaySinh = sinh, GioiTinh = gioi, QuanHe = quanHe,
            MaPhuongXa = DanhMucPhuongXa.ThanhKhe, DiaChi = "45 Hà Huy Tập", NgayTao = DateTime.UtcNow,
        };
        db.HoSoBenhNhan.AddRange(
            Tao("Nguyễn Thị Lan", new DateOnly(1995, 6, 15), GioiTinh.Nu, QuanHe.BanThan),
            Tao("Trần Gia An", homNay.AddMonths(-2).AddDays(-3), GioiTinh.Nam, QuanHe.Con),
            Tao("Trần Gia Bình", homNay.AddYears(-4), GioiTinh.Nam, QuanHe.Con));

        // Hồ sơ lễ tân tạo tại quầy (chưa có tài khoản) – trạm y tế phải gọi điện mời tiêm chủng mở rộng
        HoSoBenhNhan TaiQuay(string ten, DateOnly sinh, string gioi, string nguoiLienHe, string sdt, string? maPhuongXa, string diaChi) => new()
        {
            HoTen = ten, NgaySinh = sinh, GioiTinh = gioi, QuanHe = QuanHe.Khac, HoTenNguoiLienHe = nguoiLienHe, SdtNguoiLienHe = sdt,
            MaPhuongXa = maPhuongXa, DiaChi = diaChi, NgayTao = DateTime.UtcNow,
        };
        db.HoSoBenhNhan.AddRange(
            TaiQuay("Lê Minh Khang", homNay.AddMonths(-4), GioiTinh.Nam, "Lê Thị Hoa", "0905111222", DanhMucPhuongXa.ThanhKhe, "12 Lê Độ"),
            TaiQuay("Phạm Ngọc Hân", homNay.AddMonths(-9).AddDays(-5), GioiTinh.Nu, "Phạm Văn Tài", "0905333444", DanhMucPhuongXa.ThanhKhe, "8 Trường Chinh"),
            TaiQuay("Võ Gia Huy", homNay.AddMonths(-18), GioiTinh.Nam, "Võ Thị Mai", "0905555666", DanhMucPhuongXa.HaiChau, "20 Phan Châu Trinh"),
            // Hồ sơ cũ chưa khai phường/xã: không được mời cho tới khi bổ sung
            TaiQuay("Đặng Bảo Ngọc", homNay.AddMonths(-6), GioiTinh.Nu, "Đặng Văn Long", "0905777888", null, "Đà Nẵng"));
    }

    private static void SeedCauHinhAi(AppDbContext db, TaiKhoan quanTri) =>
        db.CauHinhAi.Add(new CauHinhAi
        {
            NguoiCapNhat = quanTri, TenCauHinh = "Chatbot tư vấn tiêm chủng", MoHinhAi = "claude-sonnet-5-5", NhietDo = 0.3m,
            DangSuDung = true, NgayCapNhat = DateTime.UtcNow,
            PromptHeThong =
                "Bạn là trợ lý tư vấn tiêm chủng của hệ thống tiêm chủng thành phố Đà Nẵng. "
                + "Trả lời bằng tiếng Việt, ngắn gọn, dễ hiểu, chỉ dựa trên tài liệu và dữ liệu hệ thống được cung cấp. "
                + "Không chẩn đoán bệnh, không thay thế ý kiến bác sĩ; với triệu chứng bất thường hoặc phản ứng nặng sau tiêm, "
                + "khuyên người dùng đến cơ sở y tế ngay. Nếu không chắc chắn, nói rõ và gợi ý gặp nhân viên tư vấn.",
        });
}
