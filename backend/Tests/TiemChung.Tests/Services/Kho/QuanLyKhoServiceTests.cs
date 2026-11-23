using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.KhoVaccine.Requests;
using TiemChung.Application.Services.Kho;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.Kho;

public class QuanLyKhoServiceTests : ServiceTestBase
{
    private readonly QuanLyKhoService _service;

    public QuanLyKhoServiceTests(TestDatabase database) : base(database)
    {
        _service = new QuanLyKhoService(Db, CurrentUser);
        DangNhap(QuanTriMau);
    }

    /// <summary>Cơ sở riêng cho mỗi test để số liệu kho không bị lẫn.</summary>
    private async Task<string> TaoCoSoAsync()
    {
        var coSo = new CoSoYTe { TenCoSo = $"Kho {Guid.NewGuid():N}", DiaChi = "Đà Nẵng", MaPhuongXa = "20263", TrangThai = true };
        Db.CoSoYTe.Add(coSo);
        await Db.SaveChangesAsync();
        return coSo.MaCoSo;
    }

    /// <summary>Số lô gắn với cơ sở của test để không trùng lô sản xuất giữa các test (mỗi test một hạn dùng khác nhau).</summary>
    private static string Lo(string maCoSo, string soLo) => $"{soLo}-{maCoSo}";

    private NhapLoRequest Request(
        string maCoSo, string soLo = "LOT-TEST", int hanConNgay = 365, int soDonVi = 100, string vaccine = "Varivax",
        string? donViTinh = null, int? soLieuMoiDonVi = null, bool congDon = false) => new(
        TimVaccine(vaccine).MaVaccine, maCoSo, Lo(maCoSo, soLo), GioVietNam.Today.AddMonths(-1), GioVietNam.Today.AddDays(hanConNgay),
        null, soDonVi, donViTinh, soLieuMoiDonVi, congDon);

    [Fact]
    public async Task NhapLo_LayQuyCachMacDinhCuaVaccine_NguonCapTheoChuongTrinh()
    {
        var maCoSo = await TaoCoSoAsync();

        var ma = await _service.NhapLoAsync(Request(maCoSo));

        var lo = await Db.LoVaccine.AsNoTracking().FirstAsync(l => l.MaLo == ma);
        var vaccine = TimVaccine("Varivax");
        Assert.Equal(vaccine.DonViTinh, lo.DonViTinh);
        Assert.Equal(100 * vaccine.SoLieuMoiDonVi, lo.SoLuongTon);
        Assert.Equal(NguonCap.Mua, lo.NguonCap);
        Assert.Equal(GioVietNam.Today, lo.NgayNhap);
    }

    [Fact]
    public async Task NhapLo_LoDaLieu_QuyRaSoLieu()
    {
        var maCoSo = await TaoCoSoAsync();

        var ma = await _service.NhapLoAsync(Request(maCoSo, soDonVi: 20, donViTinh: DonViTinh.Lo, soLieuMoiDonVi: 10));

        var lo = await Db.LoVaccine.AsNoTracking().FirstAsync(l => l.MaLo == ma);
        Assert.Equal(200, lo.SoLuongNhap);
        Assert.Equal(200, lo.SoLuongTon);
        Assert.Equal(10, lo.SoLieuMoiDonVi);
    }

    [Fact]
    public async Task NhapLo_VaccineTcmr_NguonCapNhaNuocCap()
    {
        var maCoSo = await TaoCoSoAsync();

        var ma = await _service.NhapLoAsync(Request(maCoSo, vaccine: "BCG"));

        Assert.Equal(NguonCap.NhaNuocCap, (await Db.LoVaccine.AsNoTracking().FirstAsync(l => l.MaLo == ma)).NguonCap);
    }

    [Fact]
    public async Task NhapLo_DaHetHan_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync();

        await Assert.ThrowsAsync<BadRequestException>(() => _service.NhapLoAsync(Request(maCoSo, hanConNgay: 0)));
    }

    [Fact]
    public async Task NhapLo_TrungSoLoCungCoSo_KhongCongDon_BaoXungDot_CongDon_CongVaoLoCu()
    {
        var maCoSo = await TaoCoSoAsync();
        var ma = await _service.NhapLoAsync(Request(maCoSo, "LOT-TRUNG", soDonVi: 30));

        await Assert.ThrowsAsync<ConflictException>(() => _service.NhapLoAsync(Request(maCoSo, "LOT-TRUNG", soDonVi: 20)));
        var maCongDon = await _service.NhapLoAsync(Request(maCoSo, "LOT-TRUNG", soDonVi: 20, congDon: true));

        Assert.Equal(ma, maCongDon);
        var lo = await Db.LoVaccine.AsNoTracking().FirstAsync(l => l.MaLo == ma);
        Assert.Equal(50, lo.SoLuongNhap);
        Assert.Equal(50, lo.SoLuongTon);
    }

    [Fact]
    public async Task NhapLo_CungSoLoCoSoKhac_KhacHanDung_BaoLoi_CungHanDung_TaoLoRieng()
    {
        var coSoA = await TaoCoSoAsync();
        var coSoB = await TaoCoSoAsync();
        var soLo = Lo(coSoA, "LOT-CHUNG");
        var vaccine = TimVaccine("Varivax").MaVaccine;
        var hsd = GioVietNam.Today.AddDays(300);
        await _service.NhapLoAsync(new NhapLoRequest(vaccine, coSoA, soLo, null, hsd, null, 10, null, null));

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.NhapLoAsync(new NhapLoRequest(vaccine, coSoB, soLo, null, hsd.AddDays(30), null, 10, null, null)));
        var maB = await _service.NhapLoAsync(new NhapLoRequest(vaccine, coSoB, soLo, null, hsd, null, 10, null, null));

        var traCuu = await _service.TraCuuSoLoAsync(vaccine, soLo, coSoB);
        Assert.Equal(hsd, traCuu!.HanSuDung);
        Assert.Equal(maB, traCuu.MaLoTaiCoSo);
    }

    [Fact]
    public async Task LayDanhSach_LocSapHetHanVaHetHang()
    {
        var maCoSo = await TaoCoSoAsync();
        var sapHet = await _service.NhapLoAsync(Request(maCoSo, "LOT-SAP-HET", hanConNgay: 10));
        var conHan = await _service.NhapLoAsync(Request(maCoSo, "LOT-CON-HAN", soDonVi: 5));
        await _service.BaoHuyLieuAsync(conHan, new BaoHuyLieuRequest(5, "Vỡ lọ"));

        var dsSapHet = await _service.LayDanhSachAsync(new KhoVaccineQuery { MaCoSo = maCoSo, SapHetHan = true });
        var dsHetHang = await _service.LayDanhSachAsync(new KhoVaccineQuery { MaCoSo = maCoSo, HetHang = true });

        Assert.Equal(sapHet, Assert.Single(dsSapHet.Data).MaLo);
        Assert.True(dsSapHet.Data[0].SapHetHan);
        Assert.Equal(conHan, Assert.Single(dsHetHang.Data).MaLo);
    }

    [Fact]
    public async Task BaoHuyLieu_TruTonVaGhiLyDo()
    {
        var maCoSo = await TaoCoSoAsync();
        var ma = await _service.NhapLoAsync(Request(maCoSo, soDonVi: 10));

        await _service.BaoHuyLieuAsync(ma, new BaoHuyLieuRequest(3, "Lọ bị nứt"));

        var lo = await Db.LoVaccine.AsNoTracking().FirstAsync(l => l.MaLo == ma);
        Assert.Equal(7, lo.SoLuongTon);
        Assert.Equal(3, lo.SoLieuHuy);
        Assert.Contains("hủy 3 liều – Lọ bị nứt", lo.LyDoHuy);
    }

    [Fact]
    public async Task BaoHuyLieu_VuotTon_BaoXungDot()
    {
        var maCoSo = await TaoCoSoAsync();
        var ma = await _service.NhapLoAsync(Request(maCoSo, soDonVi: 2));

        await Assert.ThrowsAsync<ConflictException>(() => _service.BaoHuyLieuAsync(ma, new BaoHuyLieuRequest(3, "x")));
    }

    [Fact]
    public async Task CapNhat_ChiSuaNgay_KhongDoiSoLuong()
    {
        var maCoSo = await TaoCoSoAsync();
        var ma = await _service.NhapLoAsync(Request(maCoSo, soDonVi: 10));
        var hsdMoi = GioVietNam.Today.AddDays(400);

        await _service.CapNhatAsync(ma, new CapNhatLoRequest(null, hsdMoi, GioVietNam.Today.AddDays(-1)));

        var lo = await Db.LoVaccine.AsNoTracking().FirstAsync(l => l.MaLo == ma);
        Assert.Equal(hsdMoi, lo.HanSuDung);
        Assert.Equal(10, lo.SoLuongTon);
    }

    [Fact]
    public async Task Xoa_LoDaHuyLieu_BaoXungDot_LoNhapNham_XoaDuoc()
    {
        var maCoSo = await TaoCoSoAsync();
        var daDung = await _service.NhapLoAsync(Request(maCoSo, "LOT-DA-DUNG"));
        var nhapNham = await _service.NhapLoAsync(Request(maCoSo, "LOT-NHAM"));
        await _service.BaoHuyLieuAsync(daDung, new BaoHuyLieuRequest(1, "Hỏng"));

        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaAsync(daDung));
        await _service.XoaAsync(nhapNham);

        Assert.False(await Db.LoVaccine.AnyAsync(l => l.MaLo == nhapNham));
    }

    [Fact]
    public async Task CanhBao_TonThapVaSapHetHan()
    {
        var maCoSo = await TaoCoSoAsync();
        await _service.NhapLoAsync(Request(maCoSo, "LOT-IT", hanConNgay: 20, soDonVi: 5));

        var canhBao = await _service.LayCanhBaoAsync(maCoSo);

        Assert.Equal(1, canhBao.SoLoSapHetHan);
        var tonThap = Assert.Single(canhBao.DsTonThap);
        Assert.Equal(5, tonThap.SoLuongTon);
        Assert.Single(canhBao.DsLoCanXuLy);
    }
}
