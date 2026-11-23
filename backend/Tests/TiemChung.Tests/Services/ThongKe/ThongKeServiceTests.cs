using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.ThongKe;
using TiemChung.Application.Services.Kho;
using TiemChung.Application.Services.ThongKe;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.ThongKe;

/// <summary>Mỗi test ghi dữ liệu vào một khoảng ngày riêng trong quá khứ nên số liệu không lẫn với test khác.</summary>
public class ThongKeServiceTests : ServiceTestBase
{
    private readonly ThongKeService _service;

    public ThongKeServiceTests(TestDatabase database) : base(database)
    {
        _service = new ThongKeService(Db, new QuanLyKhoService(Db, CurrentUser));
    }

    private static DateTime Utc(DateOnly ngay) => DateTime.SpecifyKind(ngay.ToDateTime(new TimeOnly(3, 0)), DateTimeKind.Utc);

    [Fact]
    public async Task ThongKe_DemMuiTheoNgay_TopVaccine_TheoChuongTrinh()
    {
        var ngay = new DateOnly(2020, 3, 1);
        var (_, hoSo) = await TaoNguoiDanMoiAsync();
        var hexaxim = TimVaccine("Hexaxim");
        await GhiMuiDaTiemAsync(hoSo, hexaxim, ngay);
        await GhiMuiDaTiemAsync(hoSo, hexaxim, ngay, muiThu: 2);
        await GhiMuiDaTiemAsync(hoSo, TimVaccine("Varivax"), ngay.AddDays(1));

        var tk = await _service.LayThongKeAsync(new ThongKeQuery { TuNgay = ngay, DenNgay = ngay.AddDays(2) });

        Assert.Equal(3, tk.TongMuiDaTiem);
        Assert.Equal(1, tk.SoNguoiDuocTiem);
        Assert.Equal([2, 1, 0], tk.MuiTiemTheoNgay.Select(x => x.SoMui));
        Assert.Equal(hexaxim.MaVaccine, tk.TopVaccine[0].MaVaccine);
        Assert.Equal(2, tk.TopVaccine[0].SoMui);
        Assert.Equal(new SoLuongTheoNhom(LoaiChuongTrinh.DichVu, 3), Assert.Single(tk.MuiTheoChuongTrinh));
    }

    [Fact]
    public async Task ThongKe_LocTheoCoSo_ChiTinhMuiTaiCoSoDo()
    {
        var ngay = new DateOnly(2020, 4, 1);
        var (_, hoSo) = await TaoNguoiDanMoiAsync();
        var lichSu = await GhiMuiDaTiemAsync(hoSo, TimVaccine("Hexaxim"), ngay);
        var coSoKhac = new CoSoYTe { TenCoSo = "Cơ sở thống kê test", DiaChi = "Đà Nẵng", MaPhuongXa = "20260", TrangThai = true };
        Db.CoSoYTe.Add(coSoKhac);
        await Db.SaveChangesAsync();

        var taiCoSoTiem = await _service.LayThongKeAsync(new ThongKeQuery { TuNgay = ngay, DenNgay = ngay, MaCoSo = lichSu.MaCoSo });
        var taiCoSoKhac = await _service.LayThongKeAsync(new ThongKeQuery { TuNgay = ngay, DenNgay = ngay, MaCoSo = coSoKhac.MaCoSo });

        Assert.Equal(1, taiCoSoTiem.TongMuiDaTiem);
        Assert.Equal(0, taiCoSoKhac.TongMuiDaTiem);
    }

    [Fact]
    public async Task ThongKe_DoanhThuBangTienThuTruTienHoan_PhieuTheoTrangThai()
    {
        var ngay = new DateOnly(2020, 5, 1);
        var (_, hoSo) = await TaoNguoiDanMoiAsync();
        var lichSu = await GhiMuiDaTiemAsync(hoSo, TimVaccine("Hexaxim"), ngay);
        var phieu = lichSu.ChiTiet.Phieu;
        phieu.NgayTao = Utc(ngay);
        ThanhToan TaoThanhToan(decimal soTien, string trangThai, decimal? hoan = null) => new()
        {
            MaPhieu = phieu.MaPhieu, PhuongThuc = PhuongThucThanhToan.TienMat, SoTien = soTien, TrangThai = trangThai,
            SoTienHoan = hoan, NgayThanhToan = Utc(ngay),
        };
        Db.ThanhToan.AddRange(
            TaoThanhToan(1_000_000, TrangThaiThanhToan.ThanhCong),
            TaoThanhToan(500_000, TrangThaiThanhToan.DaHoanTien, 500_000),
            TaoThanhToan(300_000, TrangThaiThanhToan.ThatBai));
        await Db.SaveChangesAsync();

        var tk = await _service.LayThongKeAsync(new ThongKeQuery { TuNgay = ngay, DenNgay = ngay });

        Assert.Equal(1_500_000, tk.DoanhThu.TongThu);
        Assert.Equal(500_000, tk.DoanhThu.TongHoan);
        Assert.Equal(1_000_000, tk.DoanhThu.DoanhThu);
        Assert.Equal(1, tk.TongPhieu);
        Assert.Equal(new SoLuongTheoNhom(TrangThaiPhieu.HoanThanh, 1), Assert.Single(tk.PhieuTheoTrangThai));
    }

    [Fact]
    public async Task ThongKe_PhanUngSauTiemTheoMucDo()
    {
        var ngay = new DateOnly(2020, 6, 1);
        var (_, hoSo) = await TaoNguoiDanMoiAsync();
        var nang = await GhiMuiDaTiemAsync(hoSo, TimVaccine("Hexaxim"), ngay);
        var binhThuong = await GhiMuiDaTiemAsync(hoSo, TimVaccine("Varivax"), ngay);
        TheoDoiSauTiem TheoDoi(LichSuTiem l, bool phanUng, string? mucDo) => new()
        {
            MaLichSu = l.MaLichSu, MaNguoiTheoDoi = DieuDuongMau.MaTaiKhoan, ThoiGianBatDau = Utc(ngay), CoPhanUng = phanUng,
            MucDo = mucDo, KetLuan = "Ổn định",
        };
        Db.TheoDoiSauTiem.AddRange(TheoDoi(nang, true, MucDoPhanUng.Nang), TheoDoi(binhThuong, false, null));
        await Db.SaveChangesAsync();

        var tk = await _service.LayThongKeAsync(new ThongKeQuery { TuNgay = ngay, DenNgay = ngay });

        Assert.Equal(2, tk.PhanUng.SoCaTheoDoi);
        Assert.Equal(1, tk.PhanUng.SoCaPhanUng);
        Assert.Equal(new SoLuongTheoNhom(MucDoPhanUng.Nang, 1), Assert.Single(tk.PhanUng.TheoMucDo));
    }

    [Fact]
    public async Task ThongKe_MacDinh30NgayGanNhat()
    {
        var tk = await _service.LayThongKeAsync(new ThongKeQuery());

        Assert.Equal(30, tk.MuiTiemTheoNgay.Count);
        Assert.Equal(tk.DenNgay, tk.MuiTiemTheoNgay[^1].Ngay);
    }

    [Theory]
    [InlineData(10, 1)]
    [InlineData(0, 400)]
    public async Task ThongKe_KhoangNgayKhongHopLe_BaoLoi(int tuNgayCongThem, int denNgayCongThem)
    {
        var goc = new DateOnly(2020, 1, 1);
        var query = new ThongKeQuery { TuNgay = goc.AddDays(tuNgayCongThem), DenNgay = goc.AddDays(denNgayCongThem) };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.LayThongKeAsync(query));
    }
}
