using System.Text;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.Vaccine.Requests;
using TiemChung.Application.Services.DanhMuc;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DanhMuc;

public class VaccineServiceTests : ServiceTestBase
{
    private readonly FakeFileStorage _files = new();
    private readonly VaccineService _service;

    public VaccineServiceTests(TestDatabase database) : base(database)
    {
        _service = new VaccineService(Db, _files);
    }

    private async Task<LuuVaccineRequest> RequestAsync(string ten, int soNhomBenh = 2, int soMui = 3)
    {
        var hang = await Db.HangSanXuat.FirstAsync();
        var dichVu = await Db.ChuongTrinhTiemChung.FirstAsync(c => c.LoaiChuongTrinh == LoaiChuongTrinh.DichVu);
        var nhomBenh = await Db.NhomBenh.OrderBy(n => n.TenNhomBenh).Take(soNhomBenh).Select(n => n.MaNhomBenh).ToListAsync();
        var phacDo = Enumerable.Range(0, soMui).Select(i => new PhacDoRequest(i * 30, i == 0 ? 2 : null, null)).ToList();
        return new LuuVaccineRequest(ten, hang.MaHang, dichVu.MaChuongTrinh, "Pháp", 2, 24, 500_000, null, "Mô tả", true, nhomBenh, phacDo);
    }

    [Fact]
    public async Task TimKiem_TheoTenBenh_TraVaccinePhongBenhDo()
    {
        var kq = await _service.TimKiemAsync(new VaccineQuery { Filter = "thủy đậu" });

        Assert.Contains(kq.Data, v => v.TenVaccine.StartsWith("Varivax"));
        Assert.All(kq.Data, v => Assert.Contains(v.DsNhomBenh, n => n.TenNhomBenh == "Thủy đậu"));
    }

    [Fact]
    public async Task TimKiem_LocChuongTrinhVaTuoi_ChiTraVaccinePhuHop()
    {
        var kq = await _service.TimKiemAsync(new VaccineQuery { LoaiChuongTrinh = LoaiChuongTrinh.Tcmr, TuoiThang = 2, PerPage = 100 });

        Assert.Contains(kq.Data, v => v.TenVaccine.StartsWith("Vắc xin 5 trong 1"));
        Assert.All(kq.Data, v =>
        {
            Assert.Equal(LoaiChuongTrinh.Tcmr, v.LoaiChuongTrinh);
            Assert.True((v.DoTuoiTu ?? 0) <= 2 && (v.DoTuoiDen ?? int.MaxValue) >= 2);
        });
    }

    [Fact]
    public async Task TimKiem_VaccineDaNgung_KhongHienThiCongKhai()
    {
        var ma = await _service.TaoAsync(await RequestAsync("Vaccine ngừng test") with { TrangThai = false });

        var kq = await _service.TimKiemAsync(new VaccineQuery { Filter = "Vaccine ngừng test" });

        Assert.Empty(kq.Data);
        await Assert.ThrowsAsync<NotFoundException>(() => _service.LayChiTietAsync(ma));
        Assert.Equal("Vaccine ngừng test", (await _service.LayChiTietQuanTriAsync(ma)).TenVaccine);
    }

    [Fact]
    public async Task LayChiTiet_TraPhacDoTheoThuTuVaNhomBenh()
    {
        var chiTiet = await _service.LayChiTietAsync(TimVaccine("Hexaxim").MaVaccine);

        Assert.Equal([1, 2, 3, 4], chiTiet.DsPhacDo.Select(p => p.MuiThu));
        Assert.Equal(6, chiTiet.DsNhomBenh.Count);
        Assert.Equal("Sanofi Pasteur", chiTiet.TenHang);
    }

    [Fact]
    public async Task CapNhat_ThayToanBoPhacDoVaNhomBenh_SoMuiBangSoDongPhacDo()
    {
        var req = await RequestAsync("Vaccine cập nhật test", soNhomBenh: 2, soMui: 3);
        var ma = await _service.TaoAsync(req);
        var nhomMoi = await Db.NhomBenh.OrderByDescending(n => n.TenNhomBenh).Select(n => n.MaNhomBenh).FirstAsync();

        await _service.CapNhatAsync(ma, req with
        {
            DsMaNhomBenh = [req.DsMaNhomBenh[0], nhomMoi],
            DsPhacDo = [new PhacDoRequest(0, 12, null), new PhacDoRequest(60, null, "Mũi nhắc")],
        });

        var chiTiet = await _service.LayChiTietQuanTriAsync(ma);
        Assert.Equal(2, chiTiet.SoMui);
        Assert.Equal([1, 2], chiTiet.DsPhacDo.Select(p => p.MuiThu));
        Assert.Equal(60, chiTiet.DsPhacDo[1].KhoangCachNgay);
        Assert.Equal(new[] { req.DsMaNhomBenh[0], nhomMoi }.Order(), chiTiet.DsNhomBenh.Select(n => n.MaNhomBenh).Order());
        Assert.Equal(2, await Db.PhacDoTiem.CountAsync(p => p.MaVaccine == ma));
    }

    [Fact]
    public async Task Tao_TrungTen_BaoXungDot()
    {
        var req = await RequestAsync("hexaxim (6 TRONG 1)");

        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task Tao_ChuongTrinhMienPhiCoGia_BaoLoi()
    {
        var tcmr = await Db.ChuongTrinhTiemChung.FirstAsync(c => c.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr);
        var req = await RequestAsync("Vaccine TCMR có giá") with { MaChuongTrinh = tcmr.MaChuongTrinh, Gia = 100_000 };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task Tao_DoTuoiTuLonHonDen_BaoLoi()
    {
        var req = await RequestAsync("Vaccine tuổi ngược") with { DoTuoiTu = 24, DoTuoiDen = 12 };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task Xoa_VaccineChuaDung_XoaCaPhacDoVaNhomBenh()
    {
        var ma = await _service.TaoAsync(await RequestAsync("Vaccine xóa test"));

        await _service.XoaAsync(ma);

        Assert.False(await Db.Vaccine.AnyAsync(v => v.MaVaccine == ma));
        Assert.False(await Db.PhacDoTiem.AnyAsync(p => p.MaVaccine == ma));
        Assert.False(await Db.VaccineNhomBenh.AnyAsync(p => p.MaVaccine == ma));
    }

    [Fact]
    public async Task Xoa_VaccineDaCoLoTrongKho_BaoXungDot()
    {
        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaAsync(TimVaccine("Varivax").MaVaccine));
    }

    [Fact]
    public async Task DoiTrangThai_NgungCungCap()
    {
        var ma = await _service.TaoAsync(await RequestAsync("Vaccine đổi trạng thái"));

        await _service.DoiTrangThaiAsync(ma, false);

        Assert.False(await Db.Vaccine.Where(v => v.MaVaccine == ma).Select(v => v.TrangThai).FirstAsync());
    }

    [Fact]
    public async Task CapNhatHinhAnh_HopLe_LuuAnhMoiVaXoaAnhCu()
    {
        var ma = await _service.TaoAsync(await RequestAsync("Vaccine có ảnh"));

        var anhCu = await _service.CapNhatHinhAnhAsync(ma, "a.png", 10, new MemoryStream(Encoding.UTF8.GetBytes("anh-1")));
        var anhMoi = await _service.CapNhatHinhAnhAsync(ma, "b.webp", 10, new MemoryStream(Encoding.UTF8.GetBytes("anh-2")));

        Assert.StartsWith("uploads/vaccine/", anhMoi);
        Assert.False(_files.Tep.ContainsKey(anhCu));
        Assert.True(_files.Tep.ContainsKey(anhMoi));
        Assert.Equal(anhMoi, (await _service.LayChiTietQuanTriAsync(ma)).HinhAnh);
    }

    [Theory]
    [InlineData("anh.gif", 100)]
    [InlineData("anh.jpg", 3 * 1024 * 1024)]
    public async Task CapNhatHinhAnh_SaiDinhDangHoacQuaLon_BaoLoi(string tenTep, long kichThuoc)
    {
        var ma = TimVaccine("Hexaxim").MaVaccine;

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.CapNhatHinhAnhAsync(ma, tenTep, kichThuoc, new MemoryStream([1, 2, 3])));
        Assert.Empty(_files.Tep);
    }

    [Fact]
    public async Task Them_MaVaccineVaMaPhacDo_CoYNghia()
    {
        var req = await RequestAsync("Vaccine mã ý nghĩa", soNhomBenh: 1, soMui: 2);
        var ma = await _service.TaoAsync(req);

        var hang = await Db.HangSanXuat.AsNoTracking().FirstAsync(h => h.MaHang == req.MaHang);
        Assert.StartsWith($"{req.MaChuongTrinh}-{req.DsMaNhomBenh[0]}-{hang.MaHang}-", ma);
        var dsMaPhacDo = await Db.PhacDoTiem.Where(p => p.MaVaccine == ma).OrderBy(p => p.MuiThu).Select(p => p.MaPhacDo).ToListAsync();
        Assert.Equal([$"{ma}-M1", $"{ma}-M2"], dsMaPhacDo);
    }

    [Fact]
    public async Task CapNhat_DoiHangSanXuat_BaoLoiVaGiuNguyenMa()
    {
        var req = await RequestAsync("Vaccine đổi hãng");
        var ma = await _service.TaoAsync(req);
        var hangKhac = await Db.HangSanXuat.FirstAsync(h => h.MaHang != req.MaHang);

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CapNhatAsync(ma, req with { MaHang = hangKhac.MaHang }));
    }

    [Fact]
    public async Task CapNhat_SuaPhacDoTaiCho_GiuMaMuiCu()
    {
        var req = await RequestAsync("Vaccine sửa phác đồ", soMui: 3);
        var ma = await _service.TaoAsync(req);

        await _service.CapNhatAsync(ma, req with { DsPhacDo = [new PhacDoRequest(0, 3, "Mũi đầu"), new PhacDoRequest(60, null, null)] });

        Db.ChangeTracker.Clear();
        var phacDo = await Db.PhacDoTiem.Where(p => p.MaVaccine == ma).OrderBy(p => p.MuiThu).ToListAsync();
        Assert.Equal([$"{ma}-M1", $"{ma}-M2"], phacDo.Select(p => p.MaPhacDo));
        Assert.Equal(3, phacDo[0].DoTuoiToiThieu);
        Assert.Equal(60, phacDo[1].KhoangCachNgay);
    }

    [Fact]
    public async Task LuuNhieuVaccineCungLuc_MoiVaccineChiDemNhomBenhCuaMinh()
    {
        var hang = await Db.HangSanXuat.FirstAsync();
        var dichVu = await Db.ChuongTrinhTiemChung.FirstAsync(c => c.LoaiChuongTrinh == LoaiChuongTrinh.DichVu);
        var nhomBenh = await Db.NhomBenh.OrderBy(n => n.TenNhomBenh).Take(3).ToListAsync();
        Domain.Entities.Vaccine Tao(string ten, IEnumerable<Domain.Entities.NhomBenh> benh)
        {
            var v = new Domain.Entities.Vaccine
            {
                TenVaccine = ten, MaHang = hang.MaHang, MaChuongTrinh = dichVu.MaChuongTrinh, TrangThai = true,
                DonViTinh = DonViTinh.BomTiem, SoLieuMoiDonVi = 1, LieuLuong = 0.5m, DuongDung = DuongDung.TiemBap,
            };
            foreach (var b in benh) v.DsVaccineNhomBenh.Add(new Domain.Entities.VaccineNhomBenh { NhomBenh = b });
            return v;
        }
        var motBenh = Tao("Vaccine 1 bệnh cùng lúc", nhomBenh.Take(1));
        var baBenh = Tao("Vaccine 3 bệnh cùng lúc", nhomBenh);
        Db.Vaccine.AddRange(motBenh, baBenh);
        await Db.SaveChangesAsync();

        Assert.StartsWith($"{dichVu.MaChuongTrinh}-{nhomBenh[0].MaNhomBenh}-{hang.MaHang}-", motBenh.MaVaccine);
        Assert.StartsWith($"{dichVu.MaChuongTrinh}-3T1-{hang.MaHang}-", baBenh.MaVaccine);
    }
}
