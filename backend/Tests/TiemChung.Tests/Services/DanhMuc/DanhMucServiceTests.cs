using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Services.DanhMuc;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DanhMuc;

public class DanhMucServiceTests : ServiceTestBase
{
    private readonly DanhMucService _service;

    public DanhMucServiceTests(TestDatabase database) : base(database)
    {
        _service = new DanhMucService(Db);
    }

    [Fact]
    public async Task LayNhomBenh_KemSoVaccineDangGan()
    {
        var ds = await _service.LayNhomBenhAsync();

        Assert.True(ds.Single(n => n.TenNhomBenh == "Thủy đậu").SoVaccine >= 1);
    }

    [Fact]
    public async Task LayChuongTrinh_CoTcmrVaDichVu()
    {
        var ds = await _service.LayChuongTrinhAsync();

        Assert.Contains(ds, c => c.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr && c.MienPhi);
        Assert.Contains(ds, c => c.LoaiChuongTrinh == LoaiChuongTrinh.DichVu && !c.MienPhi);
    }

    [Fact]
    public async Task Hang_Tao_CapNhat_Xoa()
    {
        var ma = await _service.TaoHangAsync(new LuuHangSanXuatRequest("  Hãng test  ", "Việt Nam"));
        await _service.CapNhatHangAsync(ma, new LuuHangSanXuatRequest("Hãng test mới", null));

        var hang = (await _service.LayHangSanXuatAsync()).Single(h => h.MaHang == ma);
        Assert.Equal("Hãng test mới", hang.TenHang);
        Assert.Null(hang.QuocGia);

        await _service.XoaHangAsync(ma);
        Assert.False(await Db.HangSanXuat.AnyAsync(h => h.MaHang == ma));
    }

    [Fact]
    public async Task XoaHang_DangCoVaccine_BaoXungDot()
    {
        var sanofi = await Db.HangSanXuat.FirstAsync(h => h.TenHang == "Sanofi Pasteur");

        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaHangAsync(sanofi.MaHang));
    }

    [Fact]
    public async Task TaoHang_TrungTenKhongPhanBietHoaThuong_BaoXungDot()
    {
        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoHangAsync(new LuuHangSanXuatRequest("gsk", null)));
    }

    [Fact]
    public async Task NhomBenh_Tao_CapNhat_Xoa()
    {
        var ma = await _service.TaoNhomBenhAsync(new LuuNhomBenhRequest("Bệnh test", "Mô tả"));
        await _service.CapNhatNhomBenhAsync(ma, new LuuNhomBenhRequest("Bệnh test 2", " "));

        var nhom = (await _service.LayNhomBenhAsync()).Single(n => n.MaNhomBenh == ma);
        Assert.Equal("Bệnh test 2", nhom.TenNhomBenh);
        Assert.Null(nhom.MoTa);

        await _service.XoaNhomBenhAsync(ma);
        Assert.False(await Db.NhomBenh.AnyAsync(n => n.MaNhomBenh == ma));
    }

    [Fact]
    public async Task XoaNhomBenh_DangGanVaccine_BaoXungDot()
    {
        var lao = await Db.NhomBenh.FirstAsync(n => n.TenNhomBenh == "Lao");

        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaNhomBenhAsync(lao.MaNhomBenh));
    }

    [Fact]
    public async Task CapNhatNhomBenh_KhongTonTai_Bao404()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CapNhatNhomBenhAsync("KHONG-TON-TAI", new LuuNhomBenhRequest("X", null)));
    }
}
