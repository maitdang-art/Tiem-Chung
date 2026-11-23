using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.HoSo.Requests;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.HoSo;

public class HoSoServiceTests : ServiceTestBase
{
    private readonly HoSoService _service;

    public HoSoServiceTests(TestDatabase database) : base(database)
    {
        _service = new HoSoService(Db, CurrentUser, new LichTiemRuleEngine(Db));
    }

    private static LuuHoSoRequest Request(string ten = "Bé Na", string quanHe = QuanHe.Con) =>
        new(ten, GioVietNam.Today.AddMonths(-5), GioiTinh.Nu, quanHe, null, "Đà Nẵng", null, null);

    [Fact]
    public async Task Tao_LuuPhuongXa_PhuongXaKhongHopLe_BaoLoiTheoTruong()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        var ma = await _service.TaoAsync(Request() with { MaPhuongXa = PhuongHaiChau });
        Assert.Equal(PhuongHaiChau, (await _service.LayAsync(ma)).MaPhuongXa);

        var loi = await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(Request() with { MaPhuongXa = "99999" }));
        Assert.Contains("maPhuongXa", loi.Errors!.Keys);
    }

    [Fact]
    public async Task LayCuaToi_ChiTraHoSoCuaTaiKhoanDangNhap_BanThanDauTien()
    {
        DangNhapNguoiDan();

        var ds = await _service.LayCuaToiAsync();

        Assert.Equal(3, ds.Count);
        Assert.Equal(QuanHe.BanThan, ds[0].QuanHe);
    }

    [Fact]
    public async Task Tao_CapNhat_Xoa_HoSo()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        var ma = await _service.TaoAsync(Request());
        await _service.CapNhatAsync(ma, Request("Bé Na Na"));
        Assert.Equal("Bé Na Na", (await _service.LayAsync(ma)).HoTen);

        await _service.XoaAsync(ma);
        Assert.False(await Db.HoSoBenhNhan.AnyAsync(h => h.MaHoSo == ma));
    }

    [Fact]
    public async Task Tao_HaiHoSoBanThan_BaoXungDot()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync(); // đã có hồ sơ bản thân
        DangNhap(tk);

        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(Request("Tôi", QuanHe.BanThan)));
    }

    [Fact]
    public async Task Tao_NgaySinhTuongLai_BaoLoi()
    {
        DangNhapNguoiDan();
        var req = Request() with { NgaySinh = GioVietNam.Today.AddDays(1) };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task NguoiDanKhac_KhongXemDuocHoSo()
    {
        var an = TimHoSo("Trần Gia An");
        var (tk, _) = await TaoNguoiDanMoiAsync();
        DangNhap(tk);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.LayAsync(an.MaHoSo));
    }

    [Fact]
    public async Task NhanVien_XemDuocHoSoNguoiDan()
    {
        DangNhap(BacSiMau);

        var hoSo = await _service.LayAsync(TimHoSo("Trần Gia An").MaHoSo);

        Assert.Equal("Trần Gia An", hoSo.HoTen);
    }

    [Fact]
    public async Task LichDeXuat_TreHaiThang_CoMuiDenHan()
    {
        DangNhapNguoiDan();

        var lich = await _service.LichDeXuatAsync(TimHoSo("Trần Gia An").MaHoSo);

        Assert.Contains(lich, m => m.TenVaccine.StartsWith("Vắc xin 5 trong 1") && m.MuiThu == 1 && m.TrangThai == "DEN_HAN");
    }

    /// <summary>Hồ sơ lễ tân tạo tại quầy (chưa có tài khoản) kèm một phiếu tại quầy.</summary>
    private async Task<HoSoBenhNhan> TaoHoSoTaiQuayAsync(string sdtLienHe, string? soDinhDanh = null)
    {
        var hoSo = new HoSoBenhNhan
        {
            HoTen = "Bé tại quầy", NgaySinh = new DateOnly(2024, 5, 1), GioiTinh = GioiTinh.Nam, QuanHe = QuanHe.Khac,
            SoDinhDanh = soDinhDanh, HoTenNguoiLienHe = "Mẹ bé", SdtNguoiLienHe = sdtLienHe,
            MaLienKet = $"LK{Random.Shared.Next(100_000, 999_999)}", NgayTao = DateTime.UtcNow,
        };
        Db.HoSoBenhNhan.Add(hoSo);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        return hoSo;
    }

    private static string SoDinhDanhMoi() => $"0480{Random.Shared.Next(10_000_000, 99_999_999)}";

    [Fact]
    public async Task LienKet_SoDinhDanhNgaySinhVaSdtKhop_NhanHoSo()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        var soDinhDanh = SoDinhDanhMoi();
        var hoSo = await TaoHoSoTaiQuayAsync(tk.SoDienThoai, soDinhDanh);
        DangNhap(tk);

        var ma = await _service.LienKetAsync(new LienKetHoSoRequest(soDinhDanh, null, hoSo.NgaySinh, QuanHe.Con));

        Assert.Equal(hoSo.MaHoSo, ma);
        Assert.StartsWith("HS-", ma);
        var sau = await Db.HoSoBenhNhan.AsNoTracking().FirstAsync(h => h.MaHoSo == ma);
        Assert.Equal(tk.MaTaiKhoan, sau.MaTaiKhoan);
        Assert.Equal(QuanHe.Con, sau.QuanHe);
        Assert.Null(sau.MaLienKet);
        Assert.Contains(await _service.LayCuaToiAsync(), h => h.MaHoSo == ma);
    }

    [Fact]
    public async Task LienKet_SaiNgaySinh_Bao404()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        var soDinhDanh = SoDinhDanhMoi();
        var hoSo = await TaoHoSoTaiQuayAsync(tk.SoDienThoai, soDinhDanh);
        DangNhap(tk);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.LienKetAsync(new LienKetHoSoRequest(soDinhDanh, null, hoSo.NgaySinh.AddDays(1), QuanHe.Con)));
    }

    [Fact]
    public async Task LienKet_SdtKhac_CanMaLienKet()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        var soDinhDanh = SoDinhDanhMoi();
        var hoSo = await TaoHoSoTaiQuayAsync("0999999999", soDinhDanh);
        DangNhap(tk);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.LienKetAsync(new LienKetHoSoRequest(soDinhDanh, null, hoSo.NgaySinh, QuanHe.Con)));
        var ma = await _service.LienKetAsync(new LienKetHoSoRequest(null, hoSo.MaLienKet, hoSo.NgaySinh, QuanHe.Con));

        Assert.Equal(hoSo.MaHoSo, ma);
    }

    [Fact]
    public async Task Tao_TrungSoDinhDanhHoSoTaiQuay_HuongDanLienKet()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        var soDinhDanh = SoDinhDanhMoi();
        await TaoHoSoTaiQuayAsync(tk.SoDienThoai, soDinhDanh);
        DangNhap(tk);

        var loi = await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(new LuuHoSoRequest(
            "Bé tại quầy", new DateOnly(2024, 5, 1), GioiTinh.Nam, QuanHe.Con, soDinhDanh, null, null, null)));
        Assert.Contains("Liên kết hồ sơ", loi.Message);
    }
}
