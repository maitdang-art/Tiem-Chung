using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.KhoVaccine.Requests;
using TiemChung.Application.Services;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services;

public class QuanLyKhoServiceTests : ServiceTestBase
{
    private readonly QuanLyKhoService _service;

    public QuanLyKhoServiceTests(TestDatabase database) : base(database)
    {
        _service = new QuanLyKhoService(Db);
    }

    /// <summary>Cơ sở riêng cho mỗi test để số liệu kho không bị lẫn.</summary>
    private async Task<string> TaoCoSoAsync()
    {
        var coSo = new CoSoYTe { TenCoSo = $"Kho {Guid.NewGuid():N}", DiaChi = "Đà Nẵng", QuanHuyen = "Sơn Trà", TrangThai = true };
        Db.CoSoYTe.Add(coSo);
        await Db.SaveChangesAsync();
        return coSo.MaCoSo;
    }

    private NhapLoRequest Request(string maCoSo, string soLo = "LOT-TEST", int hanConNgay = 365, int soLuong = 100) => new(
        TimVaccine("Varivax").MaVaccine, maCoSo, soLo, GioVietNam.Today.AddMonths(-1), GioVietNam.Today.AddDays(hanConNgay), null,
        NguonCap.Mua, soLuong, "Lọ 1 liều", 1);

    [Fact]
    public async Task NhapLo_TonBangSoLuongNhap()
    {
        var maCoSo = await TaoCoSoAsync();

        var ma = await _service.NhapLoAsync(Request(maCoSo));

        var lo = await Db.LoVaccine.AsNoTracking().FirstAsync(l => l.MaLo == ma);
        Assert.Equal(100, lo.SoLuongTon);
        Assert.Equal(GioVietNam.Today, lo.NgayNhap);
    }

    [Fact]
    public async Task NhapLo_DaHetHan_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync();

        await Assert.ThrowsAsync<BadRequestException>(() => _service.NhapLoAsync(Request(maCoSo, hanConNgay: 0)));
    }

    [Fact]
    public async Task NhapLo_TrungSoLoCungCoSo_BaoXungDot()
    {
        var maCoSo = await TaoCoSoAsync();
        await _service.NhapLoAsync(Request(maCoSo, "LOT-TRUNG"));

        await Assert.ThrowsAsync<ConflictException>(() => _service.NhapLoAsync(Request(maCoSo, "LOT-TRUNG")));
    }

    [Fact]
    public async Task LayDanhSach_LocSapHetHanVaHetHang()
    {
        var maCoSo = await TaoCoSoAsync();
        var sapHet = await _service.NhapLoAsync(Request(maCoSo, "LOT-SAP-HET", hanConNgay: 10));
        var conHan = await _service.NhapLoAsync(Request(maCoSo, "LOT-CON-HAN"));
        await _service.CapNhatAsync(conHan, new CapNhatLoRequest(
            "LOT-CON-HAN", null, GioVietNam.Today.AddDays(365), NguonCap.Mua, 100, 0, null, 1));

        var dsSapHet = await _service.LayDanhSachAsync(new KhoVaccineQuery { MaCoSo = maCoSo, SapHetHan = true });
        var dsHetHang = await _service.LayDanhSachAsync(new KhoVaccineQuery { MaCoSo = maCoSo, HetHang = true });

        Assert.Equal(sapHet, Assert.Single(dsSapHet.Data).MaLo);
        Assert.True(dsSapHet.Data[0].SapHetHan);
        Assert.Equal(conHan, Assert.Single(dsHetHang.Data).MaLo);
    }

    [Fact]
    public async Task CapNhat_TonLonHonNhap_BaoLoi()
    {
        var maCoSo = await TaoCoSoAsync();
        var ma = await _service.NhapLoAsync(Request(maCoSo));

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CapNhatAsync(ma, new CapNhatLoRequest(
            "LOT-TEST", null, GioVietNam.Today.AddDays(365), NguonCap.Mua, 100, 101, null, 1)));
    }

    [Fact]
    public async Task Xoa_LoDaXuatDung_BaoXungDot_LoNhapNham_XoaDuoc()
    {
        var maCoSo = await TaoCoSoAsync();
        var daXuat = await _service.NhapLoAsync(Request(maCoSo, "LOT-DA-XUAT"));
        var nhapNham = await _service.NhapLoAsync(Request(maCoSo, "LOT-NHAM"));
        await _service.CapNhatAsync(daXuat, new CapNhatLoRequest(
            "LOT-DA-XUAT", null, GioVietNam.Today.AddDays(365), NguonCap.Mua, 100, 90, null, 1));

        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaAsync(daXuat));
        await _service.XoaAsync(nhapNham);

        Assert.False(await Db.LoVaccine.AnyAsync(l => l.MaLo == nhapNham));
    }

    [Fact]
    public async Task CanhBao_TonThapVaSapHetHan()
    {
        var maCoSo = await TaoCoSoAsync();
        await _service.NhapLoAsync(Request(maCoSo, "LOT-IT", hanConNgay: 20, soLuong: 5));

        var canhBao = await _service.LayCanhBaoAsync(maCoSo);

        Assert.Equal(1, canhBao.SoLoSapHetHan);
        var tonThap = Assert.Single(canhBao.DsTonThap);
        Assert.Equal(5, tonThap.SoLuongTon);
        Assert.Single(canhBao.DsLoCanXuLy);
    }
}
