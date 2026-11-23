using System.Text;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.QuanTriAi.Requests;
using TiemChung.Application.Services.TroChuyen;
using TiemChung.Domain.Constants;
using TiemChung.Infrastructure.Ai;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.TroChuyen;

/// <summary>Quản trị AI: kho tri thức (TaiLieuAiService + KhoTriThucService) và cấu hình AI.</summary>
public class QuanTriAiServiceTests : ServiceTestBase
{
    private readonly FakeFileStorage _files = new();
    private readonly KhoTriThucService _khoTriThuc;
    private readonly TaiLieuAiService _taiLieu;
    private readonly CauHinhAiService _cauHinh;

    public QuanTriAiServiceTests(TestDatabase database) : base(database)
    {
        _khoTriThuc = new KhoTriThucService(Db, _files, new BoNhoChiMucTriThuc());
        _taiLieu = new TaiLieuAiService(Db, CurrentUser, _files, _khoTriThuc, new FakeKhoTaiLieuMau());
        _cauHinh = new CauHinhAiService(Db, CurrentUser);
        DangNhap(QuanTriMau);
    }

    private static MemoryStream Tep(string noiDung) => new(Encoding.UTF8.GetBytes(noiDung));

    private static TaoTaiLieuAiRequest Request(string ten) => new(ten, LoaiTaiLieuAi.CauHoiThuongGap);

    [Fact]
    public async Task TaiLen_LamMoiChiMuc_TimThayNgay_TatThiKhongConTimThay()
    {
        var tuKhoa = $"vacxin{Guid.NewGuid():N}"[..20];
        Assert.Empty(await _khoTriThuc.TimTaiLieuAsync(tuKhoa)); // chỉ mục đã được tạo và lưu bộ nhớ

        var ma = await _taiLieu.TaoAsync(Request("Tài liệu thử"), "thu.md", Tep($"# Câu hỏi\nThông tin về {tuKhoa} dành cho trẻ."));

        var kq = Assert.Single(await _khoTriThuc.TimTaiLieuAsync(tuKhoa));
        Assert.Equal("Tài liệu thử", kq.Nguon);

        await _taiLieu.DoiTrangThaiAsync(ma, false);
        Assert.Empty(await _khoTriThuc.TimTaiLieuAsync(tuKhoa));

        await _taiLieu.XoaAsync(ma);
        Assert.False(await Db.TaiLieuAi.AnyAsync(t => t.MaTaiLieu == ma));
        Assert.Empty(_files.Tep);
    }

    [Fact]
    public async Task TaiLen_SaiDinhDangHoacRong_BaoLoi()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => _taiLieu.TaoAsync(Request("PDF"), "a.pdf", Tep("abc")));
        await Assert.ThrowsAsync<BadRequestException>(() => _taiLieu.TaoAsync(Request("Rỗng"), "a.txt", Tep("   ")));
        await Assert.ThrowsAsync<BadRequestException>(
            () => _taiLieu.TaoAsync(Request("Nhị phân"), "a.txt", new MemoryStream([0xFF, 0xFE, 0xC3, 0x28])));
    }

    [Fact]
    public async Task NapTaiLieuMau_LanHaiKhongThemTrung()
    {
        Assert.Equal(1, await _taiLieu.NapTaiLieuMauAsync());
        Assert.Equal(0, await _taiLieu.NapTaiLieuMauAsync());

        Assert.NotEmpty(await _taiLieu.TimThuAsync("theo dõi sau tiêm bao lâu"));
    }

    [Fact]
    public void KhoTaiLieuMau_DocDuocTaiLieuNhungSan()
    {
        var ds = new KhoTaiLieuMau().LayDanhSach();

        Assert.True(ds.Count >= 2);
        Assert.All(ds, t => Assert.Contains(t.LoaiTaiLieu, LoaiTaiLieu.TatCa));
        Assert.Contains(ds, t => t.NoiDung.Contains("30 phút") && t.NoiDung.Contains("24 giờ"));
    }

    [Fact]
    public async Task KhoTriThuc_TimVaccineTheoTenBenh()
    {
        var dong = await _khoTriThuc.TimVaccineAsync("vắc xin phòng thủy đậu giá bao nhiêu");

        Assert.NotEmpty(dong);
        Assert.Contains("Varivax", dong[0]);
        Assert.Contains("đ/mũi", dong[0]);
    }

    [Fact]
    public async Task KichHoat_LuonChiMotCauHinhDangDung()
    {
        var moi = await _cauHinh.TaoAsync(new LuuCauHinhAiRequest("Thử nghiệm", "claude-opus-5-5", "Bạn là trợ lý.", 0.5m));
        Assert.False((await _cauHinh.LayDanhSachAsync()).Single(c => c.MaCauHinh == moi).DangSuDung); // đã có cấu hình khác đang dùng

        await _cauHinh.KichHoatAsync(moi);

        var ds = await _cauHinh.LayDanhSachAsync();
        var dangDung = Assert.Single(ds, c => c.DangSuDung);
        Assert.Equal(moi, dangDung.MaCauHinh);
        await Assert.ThrowsAsync<ConflictException>(() => _cauHinh.XoaAsync(moi));

        var cu = ds.First(c => !c.DangSuDung).MaCauHinh;
        await _cauHinh.KichHoatAsync(cu);
        await _cauHinh.XoaAsync(moi);
        Assert.Single(await _cauHinh.LayDanhSachAsync(), c => c.DangSuDung);
    }

    [Fact]
    public async Task CapNhat_CauHinhKhongTonTai_BaoKhongTimThay()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _cauHinh.CapNhatAsync("KHONG-TON-TAI", new LuuCauHinhAiRequest("X", "claude-opus-5-5", "P", 0.2m)));
    }
}
