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
        var (trungTam, tram) = SeedCoSo(db);
        var tk = SeedTaiKhoan(db, vaiTro, trungTam, tram, matKhau);
        var vaccine = SeedVaccine(db, tcmr, dichVu);
        SeedLichTcmr(db, tcmr, vaccine);
        SeedKho(db, vaccine, trungTam, tram);
        SeedKhungGio(db, trungTam);
        SeedDotTcmr(db, tcmr, tram, vaccine, tk.QuanTri);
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

    private static (CoSoYTe TrungTam, CoSoYTe Tram) SeedCoSo(AppDbContext db)
    {
        var trungTam = new CoSoYTe
        {
            TenCoSo = "Trung tâm Tiêm chủng Hải Châu (mẫu)", DiaChi = "123 Lê Duẩn, phường Hải Châu, Đà Nẵng", QuanHuyen = "Hải Châu",
            SoDienThoai = "02363000001", GioLamViec = "7h30–17h00, Thứ 2 – Chủ nhật", TrangThai = true,
        };
        var tram = new CoSoYTe
        {
            TenCoSo = "Trạm Y tế phường Thanh Khê (mẫu)", DiaChi = "45 Hà Huy Tập, phường Thanh Khê, Đà Nẵng", QuanHuyen = "Thanh Khê",
            SoDienThoai = "02363000002", GioLamViec = "7h00–11h00; tiêm chủng mở rộng theo đợt hằng tháng", TrangThai = true,
        };
        var hoaKhanh = new CoSoYTe
        {
            TenCoSo = "Trung tâm Tiêm chủng Hòa Khánh (mẫu)", DiaChi = "10 Âu Cơ, phường Hòa Khánh, Đà Nẵng", QuanHuyen = "Liên Chiểu",
            SoDienThoai = "02363000003", GioLamViec = "7h30–17h00, Thứ 2 – Thứ 7", TrangThai = true,
        };
        db.CoSoYTe.AddRange(trungTam, tram, hoaKhanh);
        return (trungTam, tram);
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

    private static Dictionary<string, Vaccine> SeedVaccine(AppDbContext db, ChuongTrinhTiemChung tcmr, ChuongTrinhTiemChung dichVu)
    {
        var hang = DanhMucMau.HangSanXuat.ToDictionary(h => h.Ten, h => new HangSanXuat { TenHang = h.Ten, QuocGia = h.QuocGia });
        var benh = DanhMucMau.NhomBenh.ToDictionary(b => b.Ten, b => new NhomBenh { TenNhomBenh = b.Ten, MoTa = b.MoTa });
        db.HangSanXuat.AddRange(hang.Values);
        db.NhomBenh.AddRange(benh.Values);

        var ds = new Dictionary<string, Vaccine>();
        foreach (var m in DanhMucMau.Vaccine)
        {
            var v = new Vaccine
            {
                Hang = hang[m.Hang], ChuongTrinh = m.Tcmr ? tcmr : dichVu, TenVaccine = m.Ten, NguonGoc = m.NguonGoc,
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

    private static void SeedKho(AppDbContext db, Dictionary<string, Vaccine> vaccine, CoSoYTe trungTam, CoSoYTe tram)
    {
        var homNay = GioVietNam.Today;
        var stt = 0;
        foreach (var m in DanhMucMau.Vaccine)
        {
            stt++;
            var tcmr = m.Tcmr;
            db.LoVaccine.Add(new LoVaccine
            {
                Vaccine = vaccine[m.Ten], CoSo = tcmr ? tram : trungTam, SoLo = $"LOT{homNay:yyMM}{stt:D3}",
                NgaySanXuat = homNay.AddMonths(-3), HanSuDung = homNay.AddMonths(15), NgayNhap = homNay.AddDays(-10),
                NguonCap = tcmr ? NguonCap.NhaNuocCap : NguonCap.Mua, SoLuongNhap = 200, SoLuongTon = 200,
                QuyCachDongGoi = tcmr ? "Lọ 10 liều" : "Bơm tiêm nạp sẵn 1 liều", SoLieuMoiLo = tcmr ? 10 : 1,
            });
        }
    }

    /// <summary>Khung giờ 14 ngày tới tại trung tâm dịch vụ: mỗi giờ 1 ca, tối đa 10 người.</summary>
    private static void SeedKhungGio(AppDbContext db, CoSoYTe trungTam)
    {
        int[] gioBatDau = [7, 8, 9, 10, 13, 14, 15, 16];
        for (var i = 1; i <= 14; i++)
        {
            var ngay = GioVietNam.Today.AddDays(i);
            db.KhungGio.AddRange(gioBatDau.Select(h => new KhungGio
            {
                CoSo = trungTam, Ngay = ngay, GioBatDau = new TimeOnly(h, h == 7 ? 30 : 0), GioKetThuc = new TimeOnly(h + 1, 0),
                SoLuongToiDa = 10, SoLuongDaDat = 0,
            }));
        }
    }

    private static void SeedDotTcmr(
        AppDbContext db, ChuongTrinhTiemChung tcmr, CoSoYTe tram, Dictionary<string, Vaccine> vaccine, TaiKhoan quanTri)
    {
        var ngay = GioVietNam.Today.AddDays(7);
        var dot = new DotTiemChung
        {
            ChuongTrinh = tcmr, CoSo = tram, NguoiTao = quanTri,
            TenDot = $"Tiêm chủng mở rộng tháng {ngay:MM/yyyy} – Trạm Y tế phường Thanh Khê",
            NgayBatDau = ngay, NgayKetThuc = ngay, GioBatDau = new TimeOnly(7, 30), GioKetThuc = new TimeOnly(11, 0),
            DoTuoiTuThang = 0, DoTuoiDenThang = 72, SoLuongToiDa = 80, TrangThai = TrangThaiDot.SapDienRa,
        };
        db.DotTiemChung.Add(dot);
        string[] trongDot =
        [
            "Vắc xin 5 trong 1 DPT-VGB-Hib (TCMR)", "Vắc xin bại liệt uống bOPV", "Vắc xin bại liệt tiêm IPV",
            "Vắc xin Sởi (MVVAC)", "Vắc xin Sởi – Rubella (MRVAC)", "Vắc xin DPT nhắc lại", "Viêm não Nhật Bản (Jevax)",
        ];
        db.DotTiemVaccine.AddRange(trongDot.Select(t => new DotTiemVaccine { Dot = dot, Vaccine = vaccine[t], SoLuongCap = 100 }));
    }

    /// <summary>Gia đình chị Lan: bản thân, bé An (vừa đủ 2 tháng – đến lịch TCMR mũi đầu), bé Bình (4 tuổi).</summary>
    private static void SeedHoSoMau(AppDbContext db, TaiKhoan nguoiDan)
    {
        var homNay = GioVietNam.Today;
        HoSoBenhNhan Tao(string ten, DateOnly sinh, string gioi, string quanHe) => new()
        {
            TaiKhoan = nguoiDan, HoTen = ten, NgaySinh = sinh, GioiTinh = gioi, QuanHe = quanHe,
            DiaChi = "Phường Thanh Khê, Đà Nẵng", NgayTao = DateTime.UtcNow,
        };
        db.HoSoBenhNhan.AddRange(
            Tao("Nguyễn Thị Lan", new DateOnly(1995, 6, 15), GioiTinh.Nu, QuanHe.BanThan),
            Tao("Trần Gia An", homNay.AddMonths(-2).AddDays(-3), GioiTinh.Nam, QuanHe.Con),
            Tao("Trần Gia Bình", homNay.AddYears(-4), GioiTinh.Nam, QuanHe.Con));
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
