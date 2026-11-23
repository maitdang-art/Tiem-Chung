using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.Tcmr;

public class DotTiemServiceTests : TcmrTestBase
{
    private readonly DotTiemService _service;

    public DotTiemServiceTests(TestDatabase database) : base(database)
    {
        _service = new DotTiemService(Db, CurrentUser, TaoThongBaoService(), new PhieuQuaHanService(Db, TaoThongBaoService()));
    }

    private async Task<LuuDotTiemRequest> RequestAsync(DateOnly? ngay = null, params string[] vaccine)
    {
        var ngayDot = ngay ?? GioVietNam.Today.AddDays(10);
        string[] ds = vaccine.Length > 0 ? vaccine : ["Vắc xin 5 trong 1", "Vắc xin bại liệt uống"];
        return new LuuDotTiemRequest(
            "Đợt TCMR thử nghiệm", (await TramYTeAsync()).MaCoSo, ngayDot, ngayDot, new TimeOnly(7, 30), new TimeOnly(11, 0), 0, 24, 40,
            ds.Select(v => new DotVaccineRequest(TimVaccine(v).MaVaccine, 50)).ToList());
    }

    private Task DoiTrangThaiAsync(DotTiemChung dot, string trangThai, string? lyDo = null) =>
        _service.DoiTrangThaiAsync(dot.MaDot, new DoiTrangThaiDotRequest(trangThai, lyDo));

    [Fact]
    public async Task Tao_LuuNguoiTaoTrangThaiVaVaccine()
    {
        DangNhap(QuanTriMau);

        var ma = await _service.TaoAsync(await RequestAsync());

        var dot = await _service.LayAsync(ma);
        Assert.Equal(TrangThaiDot.SapDienRa, dot.TrangThai);
        Assert.Equal(2, dot.Vaccine.Count);
        Assert.Equal(40, dot.ConLai);
        Assert.Equal(QuanTriMau.MaTaiKhoan, (await Db.DotTiemChung.AsNoTracking().FirstAsync(d => d.MaDot == ma)).MaNguoiTao);
    }

    [Fact]
    public async Task Tao_DotCuaTram_PhamViLaPhuongCuaTram_BoQuaPhamViGuiLen()
    {
        DangNhap(QuanTriMau);
        var tram = await TramYTeAsync();

        var ma = await _service.TaoAsync(await RequestAsync() with { PhamVi = [PhuongHaiChau] });

        var dot = await _service.LayAsync(ma);
        Assert.Equal(tram.MaPhuongXa, Assert.Single(dot.PhamVi).MaPhuongXa);
    }

    [Fact]
    public async Task Tao_DotCuaTrungTam_LuuPhamViDaChon_SuaDuoc()
    {
        DangNhap(QuanTriMau);
        var trungTam = await Db.CoSoYTe.AsNoTracking().FirstAsync(c => c.MaCoSo.StartsWith("TT-"));
        var request = await RequestAsync() with { MaCoSo = trungTam.MaCoSo, PhamVi = [PhuongHaiChau, PhuongThanhKhe] };

        var ma = await _service.TaoAsync(request);
        Assert.Equal(2, (await _service.LayAsync(ma)).PhamVi.Count);

        await _service.CapNhatAsync(ma, request with { PhamVi = [] }); // bỏ hết = toàn thành phố
        Assert.Empty((await _service.LayAsync(ma)).PhamVi);
    }

    [Fact]
    public async Task Tao_PhamViKhongHopLe_BaoLoiTheoTruong()
    {
        DangNhap(QuanTriMau);
        var trungTam = await Db.CoSoYTe.AsNoTracking().FirstAsync(c => c.MaCoSo.StartsWith("TT-"));

        var loi = await Assert.ThrowsAsync<BadRequestException>(async () =>
            await _service.TaoAsync(await RequestAsync() with { MaCoSo = trungTam.MaCoSo, PhamVi = ["99999"] }));
        Assert.Contains("phamVi", loi.Errors!.Keys);
    }

    [Fact]
    public async Task Tao_VaccineDichVu_BaoLoi()
    {
        DangNhap(QuanTriMau);

        await Assert.ThrowsAsync<BadRequestException>(async () => await _service.TaoAsync(await RequestAsync(null, "Hexaxim")));
    }

    [Fact]
    public async Task Tao_NgayQuaKhu_BaoLoiTheoTruong()
    {
        DangNhap(QuanTriMau);

        var loi = await Assert.ThrowsAsync<BadRequestException>(async () =>
            await _service.TaoAsync(await RequestAsync(GioVietNam.Today.AddDays(-1))));
        Assert.Contains("ngayBatDau", loi.Errors!.Keys);
    }

    [Fact]
    public async Task CapNhat_ChuaCoDangKy_DoiDanhSachVaccine()
    {
        DangNhap(QuanTriMau);
        var ma = await _service.TaoAsync(await RequestAsync());

        await _service.CapNhatAsync(ma, await RequestAsync(null, "Vắc xin 5 trong 1", "Vắc xin Sởi (MVVAC)"));

        var ten = (await _service.LayAsync(ma)).Vaccine.Select(v => v.TenVaccine).ToList();
        Assert.Equal(2, ten.Count);
        Assert.Contains(ten, t => t.StartsWith("Vắc xin Sởi (MVVAC)"));
        Assert.DoesNotContain(ten, t => t.StartsWith("Vắc xin bại liệt uống"));
    }

    [Fact]
    public async Task CapNhat_DaCoDangKy_KhongDoiNgay()
    {
        // Ngày mới phải cùng tháng với ngày cũ: đổi tháng bị chặn bởi quy tắc khác (tháng là một phần mã đợt)
        var ngay = GioVietNam.Today.AddDays(7);
        if (ngay.AddDays(1).Month != ngay.Month) ngay = ngay.AddDays(2);
        var dot = await TaoDotAsync(ngay);
        var (tk, tre) = await TaoTreAsync();
        await DangKyAsync(dot, tk, tre);
        DangNhap(QuanTriMau);

        var req = await RequestAsync(dot.NgayBatDau.AddDays(1), "Vắc xin 5 trong 1");

        await Assert.ThrowsAsync<ConflictException>(() => _service.CapNhatAsync(dot.MaDot, req));
    }

    [Fact]
    public async Task CapNhat_BoVaccineDaCoNguoiDangKy_BaoXungDot()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        await DangKyAsync(dot, tk, tre);
        DangNhap(QuanTriMau);

        var req = (await RequestAsync(dot.NgayBatDau, "Vắc xin bại liệt uống")) with { DoTuoiDenThang = 72 };

        await Assert.ThrowsAsync<ConflictException>(() => _service.CapNhatAsync(dot.MaDot, req));
    }

    [Fact]
    public async Task Xoa_ChuaCoDangKy_XoaDuoc_DaCoDangKy_BaoXungDot()
    {
        var trong = await TaoDotAsync();
        var coNguoi = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        await DangKyAsync(coNguoi, tk, tre);
        DangNhap(QuanTriMau);

        await _service.XoaAsync(trong.MaDot);

        Assert.False(await Db.DotTiemChung.AnyAsync(d => d.MaDot == trong.MaDot));
        await Assert.ThrowsAsync<ConflictException>(() => _service.XoaAsync(coNguoi.MaDot));
    }

    [Fact]
    public async Task DoiTrangThai_SapDienRaSangKetThuc_BaoXungDot()
    {
        var dot = await TaoDotAsync();
        DangNhap(QuanTriMau);

        await Assert.ThrowsAsync<ConflictException>(() => DoiTrangThaiAsync(dot, TrangThaiDot.DaKetThuc));
    }

    [Fact]
    public async Task DoiTrangThai_DangDienRaTruocNgayBatDau_BaoXungDot()
    {
        var dot = await TaoDotAsync();
        DangNhap(QuanTriMau);

        await Assert.ThrowsAsync<ConflictException>(() => DoiTrangThaiAsync(dot, TrangThaiDot.DangDienRa));
    }

    [Fact]
    public async Task DoiTrangThai_DienRaRoiKetThuc_TheoNgay()
    {
        var dot = await TaoDotAsync(ngay: GioVietNam.Today);
        DangNhap(QuanTriMau);

        await DoiTrangThaiAsync(dot, TrangThaiDot.DangDienRa);
        await DoiTrangThaiAsync(dot, TrangThaiDot.DaKetThuc);

        Assert.Equal(TrangThaiDot.DaKetThuc, (await _service.LayAsync(dot.MaDot)).TrangThai);
    }

    [Fact]
    public async Task DoiTrangThai_TamDungThieuLyDo_BaoLoi()
    {
        var dot = await TaoDotAsync();
        DangNhap(QuanTriMau);

        await Assert.ThrowsAsync<BadRequestException>(() => DoiTrangThaiAsync(dot, TrangThaiDot.TamDung, " "));
    }

    [Fact]
    public async Task DoiTrangThai_TamDungRoiTiepTuc_BaoNguoiDangKyVaGiuPhieu()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        var maPhieu = await DangKyAsync(dot, tk, tre);
        DangNhap(QuanTriMau);

        await DoiTrangThaiAsync(dot, TrangThaiDot.TamDung, "Có phản ứng nặng sau tiêm, chờ điều tra");
        await DoiTrangThaiAsync(dot, TrangThaiDot.SapDienRa);

        Assert.Equal(2, await DemThongBaoAsync(tk.MaTaiKhoan, LoaiThongBao.HeThong, dot.MaDot));
        Assert.Equal(TrangThaiPhieu.DaDatLich, (await Db.PhieuDangKy.AsNoTracking().FirstAsync(p => p.MaPhieu == maPhieu)).TrangThai);
    }

    [Fact]
    public async Task DoiTrangThai_HuyDot_HuyPhieuVaBaoTungNguoiDangKy()
    {
        var dot = await TaoDotAsync();
        var (a, treA) = await TaoTreAsync();
        var (b, treB) = await TaoTreAsync();
        var phieuA = await DangKyAsync(dot, a, treA);
        var phieuB = await DangKyAsync(dot, b, treB, "Vắc xin bại liệt uống");
        DangNhap(QuanTriMau);
        Realtime.DaGui.Clear();

        await DoiTrangThaiAsync(dot, TrangThaiDot.DaHuy, "Thiếu vắc xin");

        var phieu = await Db.PhieuDangKy.Include(p => p.DsChiTietPhieuDangKy).AsNoTracking()
            .Where(p => p.MaPhieu == phieuA || p.MaPhieu == phieuB).ToListAsync();
        Assert.All(phieu, p =>
        {
            Assert.Equal(TrangThaiPhieu.DaHuy, p.TrangThai);
            Assert.Contains("Thiếu vắc xin", p.LyDo);
            Assert.All(p.DsChiTietPhieuDangKy, c => Assert.Equal(TrangThaiChiTiet.DaHuy, c.TrangThai));
        });
        Assert.Equal(1, await DemThongBaoAsync(a.MaTaiKhoan, LoaiThongBao.HeThong, dot.MaDot));
        Assert.Equal(1, await DemThongBaoAsync(b.MaTaiKhoan, LoaiThongBao.HeThong, dot.MaDot));
        Assert.Equal(2, Realtime.DaGui.Count);
        await Assert.ThrowsAsync<ConflictException>(() => DoiTrangThaiAsync(dot, TrangThaiDot.SapDienRa));
    }

    [Fact]
    public async Task LayDangKy_TraPhieuCuaDotKemMui()
    {
        var dot = await TaoDotAsync();
        var (tk, tre) = await TaoTreAsync();
        await DangKyAsync(dot, tk, tre);
        DangNhap(QuanTriMau);

        var ds = await _service.LayDangKyAsync(dot.MaDot, new DangKyDotQuery());

        var dong = Assert.Single(ds.Data);
        Assert.Equal(tre.HoTen, dong.HoTen);
        Assert.Equal(tk.SoDienThoai, dong.SoDienThoai);
        Assert.Single(dong.Mui);
    }

    [Fact]
    public async Task LayDanhSach_LocTheoTrangThai()
    {
        var huy = await TaoDotAsync(trangThai: TrangThaiDot.DaHuy);
        DangNhap(QuanTriMau);

        var ds = await _service.LayDanhSachAsync(new DotTiemQuery { TrangThai = TrangThaiDot.DaHuy, PerPage = 100 });

        Assert.Contains(ds.Data, d => d.MaDot == huy.MaDot);
        Assert.All(ds.Data, d => Assert.Equal(TrangThaiDot.DaHuy, d.TrangThai));
    }

    [Fact]
    public async Task Tao_VaccineKhongAiTrongDoTuoiCuaDotTiemDuoc_CanhBao_XacNhanThiLuu()
    {
        DangNhap(QuanTriMau);
        // Đợt cho trẻ 0–6 tháng nhưng có vắc xin Sởi – Rubella (từ 18 tháng)
        var req = await RequestAsync(null, "Vắc xin 5 trong 1", "Vắc xin Sởi – Rubella") with { DoTuoiTuThang = 0, DoTuoiDenThang = 6 };

        var loi = await Assert.ThrowsAsync<CanhBaoException>(() => _service.TaoAsync(req));
        var canhBao = Assert.Single(loi.Errors![CanhBaoException.Khoa]);
        Assert.Contains("Sởi – Rubella", canhBao);

        Assert.False(string.IsNullOrEmpty(await _service.TaoAsync(req with { BoQuaCanhBao = true })));
    }

    [Fact]
    public async Task Tao_DotRongHonKhoangTuoiVaccine_KhongCanhBao()
    {
        DangNhap(QuanTriMau);
        // Đợt 0–24 tháng có vắc xin Sởi (từ 9 tháng): một phần trẻ tiêm được – bình thường
        var req = await RequestAsync(null, "Vắc xin 5 trong 1", "Vắc xin Sởi (MVVAC)");

        Assert.False(string.IsNullOrEmpty(await _service.TaoAsync(req)));
    }
}
