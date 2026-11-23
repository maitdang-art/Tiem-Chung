using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Tests.Infrastructure;

/// <summary>
/// Lớp cha cho test module tiêm chủng mở rộng: tạo đợt riêng cho từng test (không sửa đợt mẫu),
/// tạo trẻ theo tháng tuổi và đăng ký đợt bằng service thật.
/// </summary>
public abstract class TcmrTestBase(TestDatabase database) : ServiceTestBase(database)
{
    /// <summary>Vắc xin của đợt mẫu ở trạm y tế (xem DataSeeder.SeedDotTcmr).</summary>
    private static readonly string[] VaccineTrongDot =
    [
        "Vắc xin 5 trong 1", "Vắc xin bại liệt uống", "Vắc xin bại liệt tiêm", "Vắc xin Sởi (MVVAC)",
        "Vắc xin Sởi – Rubella", "Vắc xin DPT nhắc lại", "Viêm não Nhật Bản (Jevax)",
    ];

    protected ThongBaoService TaoThongBaoService() => new(Db, CurrentUser, Realtime);

    protected DieuKienTcmrService TaoDieuKienService() => new(new LichTiemRuleEngine(Db));

    protected DangKyTcmrService TaoDangKyService() =>
        new(Db, CurrentUser, new HoSoService(Db, CurrentUser, new LichTiemRuleEngine(Db)), TaoDieuKienService());

    protected async Task<CoSoYTe> TramYTeAsync() => await Db.CoSoYTe.FirstAsync(c => c.TenCoSo.StartsWith("Trạm Y tế phường Thanh Khê"));

    /// <summary>
    /// Đợt TCMR mới ở trạm y tế, mặc định sau 7 ngày, trẻ 0–72 tháng, đủ 7 vắc xin của đợt mẫu.
    /// Phạm vi địa bàn mặc định = phường của trạm; truyền mảng rỗng = toàn thành phố.
    /// </summary>
    protected async Task<DotTiemChung> TaoDotAsync(
        DateOnly? ngay = null, int soLuongToiDa = 50, int soLuongCap = 100, string trangThai = TrangThaiDot.SapDienRa,
        string[]? phamVi = null)
    {
        var tram = await TramYTeAsync();
        var ngayDot = ngay ?? GioVietNam.Today.AddDays(7);
        var tcmr = await Db.ChuongTrinhTiemChung.FirstAsync(c => c.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr);
        var dot = new DotTiemChung
        {
            MaChuongTrinh = tcmr.MaChuongTrinh, MaCoSo = tram.MaCoSo, MaNguoiTao = QuanTriMau.MaTaiKhoan,
            TenDot = $"Đợt test {Guid.NewGuid():N}"[..20], NgayBatDau = ngayDot, NgayKetThuc = ngayDot,
            GioBatDau = new TimeOnly(7, 30), GioKetThuc = new TimeOnly(11, 0), DoTuoiTuThang = 0, DoTuoiDenThang = 72,
            SoLuongToiDa = soLuongToiDa, TrangThai = trangThai,
        };
        foreach (var ten in VaccineTrongDot)
            dot.DsDotTiemVaccine.Add(new DotTiemVaccine { MaVaccine = TimVaccine(ten).MaVaccine, SoLuongCap = soLuongCap });
        foreach (var maPhuongXa in phamVi ?? [tram.MaPhuongXa])
            dot.DsDotTiemPhuongXa.Add(new DotTiemPhuongXa { MaPhuongXa = maPhuongXa });
        Db.DotTiemChung.Add(dot);
        await Db.SaveChangesAsync();
        return dot;
    }

    /// <summary>Tài khoản mới có 1 hồ sơ là trẻ đủ <paramref name="thangTuoi"/> tháng (cộng 3 ngày) tính đến hôm nay.</summary>
    protected Task<(TaiKhoan TaiKhoan, HoSoBenhNhan HoSo)> TaoTreAsync(int thangTuoi = 2, string? maPhuongXa = PhuongThanhKhe) =>
        TaoNguoiDanMoiAsync(GioVietNam.Today.AddMonths(-thangTuoi).AddDays(-3), maPhuongXa);

    /// <summary>Đăng nhập tài khoản rồi đăng ký hồ sơ vào đợt (mặc định mũi 5 trong 1).</summary>
    protected async Task<string> DangKyAsync(DotTiemChung dot, TaiKhoan tk, HoSoBenhNhan hoSo, string vaccine = "Vắc xin 5 trong 1")
    {
        DangNhap(tk);
        var ketQua = await TaoDangKyService().DangKyAsync(dot.MaDot, new DangKyDotRequest(hoSo.MaHoSo, [TimVaccine(vaccine).MaVaccine]));
        return ketQua.MaPhieu;
    }

    protected Task<int> DemThongBaoAsync(string maTaiKhoan, string loai, string? maDot = null) =>
        Db.ThongBao.CountAsync(t => t.MaNguoiNhan == maTaiKhoan && t.LoaiThongBao == loai && (maDot == null || t.MaDot == maDot));
}
