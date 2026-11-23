using TiemChung.Application.Common.Ai;
using TiemChung.Infrastructure.Ai;
using Xunit;

namespace TiemChung.Tests.Services.TroChuyen;

/// <summary>Phần truy xuất của RAG và bản AI ngoại tuyến – logic thuần, không cần CSDL.</summary>
public class ChiMucTriThucTests
{
    private static readonly ChiMucTriThuc ChiMuc = ChiMucTriThuc.Tao([
        ("Phản ứng sau tiêm", "# Phản ứng sau tiêm\nSốt nhẹ, sưng đau chỗ tiêm thường tự hết sau 1–3 ngày.\n\n"
                              + "# Dấu hiệu nặng\nSốt cao trên 39 độ, co giật, khó thở thì đưa ngay đến cơ sở y tế."),
        ("Tiêm chủng mở rộng", "Vắc xin trong chương trình tiêm chủng mở rộng được tiêm miễn phí cho trẻ em."),
        ("Viêm gan B", "Vắc xin viêm gan B sơ sinh tiêm trong vòng 24 giờ sau sinh."),
    ]);

    [Fact]
    public void TimKiem_CauHoiKhongDau_VanTimDungDoan()
    {
        var kq = ChiMuc.TimKiem("tre bi co giat sau tiem phai lam sao", 3);

        Assert.NotEmpty(kq);
        Assert.Contains("co giật", kq[0].NoiDung);
    }

    [Fact]
    public void TimKiem_XepHangTheoDoTrungTuKhoa()
    {
        var kq = ChiMuc.TimKiem("Tiêm viêm gan B cho trẻ sơ sinh khi nào?", 3);

        Assert.Equal("Viêm gan B", kq[0].Nguon);
        Assert.True(kq.Zip(kq.Skip(1)).All(p => p.First.Diem >= p.Second.Diem));
    }

    [Fact]
    public void TimKiem_KhongLienQuan_TraRong()
    {
        Assert.Empty(ChiMuc.TimKiem("giá vé máy bay đi Hà Nội", 3));
    }

    [Fact]
    public void CatDoan_MoiTieuDeMotDoan_GiuTieuDeLamNguCanh()
    {
        var doan = ChiMucTriThuc.CatDoan("# A\nnội dung a\n\n# B\nnội dung b");

        Assert.Equal(["A\nnội dung a", "B\nnội dung b"], doan);
    }

    [Fact]
    public void CatDoan_DoanQuaDai_CatThanhNhieuDoanNgan()
    {
        var dai = string.Join(" ", Enumerable.Repeat("Câu văn dài để kiểm tra cắt đoạn.", 100));

        var doan = ChiMucTriThuc.CatDoan(dai, 200);

        Assert.True(doan.Count > 1);
        Assert.All(doan, d => Assert.True(d.Length <= 200));
    }

    [Theory]
    [InlineData("Gặp nhân viên", true)]
    [InlineData("cho tôi gặp tư vấn viên", true)]
    [InlineData("GAP NHAN VIEN!", true)]
    [InlineData("Sau tiêm bao lâu thì cần gặp nhân viên y tế để kiểm tra lại vết tiêm?", false)]
    [InlineData("Vắc xin 6 trong 1 giá bao nhiêu?", false)]
    public void LaYeuCauGapNhanVien(string tinNhan, bool ketQua) =>
        Assert.Equal(ketQua, VanBanTiengViet.LaYeuCauGapNhanVien(tinNhan));

    [Fact]
    public async Task Offline_TraLoiTuTaiLieuVaRuleEngine_CoGhiChuNgoaiTuyen()
    {
        var nguCanh = new NguCanhAi(
            [new DoanTriThuc("Phản ứng sau tiêm", "Sốt nhẹ thường tự hết.", 1)], [],
            ["- [ĐẾN HẠN] Vắc xin 5 trong 1 – mũi 1: tiêm được từ ngày 01/11/2026."]);

        var traLoi = await new OfflineAiChatProvider().TraLoiAsync(new AiYeuCau("m", 0.3m, "prompt", [], nguCanh));

        Assert.StartsWith(NoiDungAi.GhiChuNgoaiTuyen, traLoi);
        Assert.Contains("[Phản ứng sau tiêm]", traLoi);
        Assert.Contains("Vắc xin 5 trong 1", traLoi);
        Assert.Contains(NoiDungAi.LoiNhacThamKhao, traLoi);
    }

    [Fact]
    public async Task Offline_KhongCoNguCanh_GoiYGapNhanVien()
    {
        var traLoi = await new OfflineAiChatProvider().TraLoiAsync(new AiYeuCau("m", 0.3m, "prompt", [], NguCanhAi.Rong));

        Assert.Contains("Gặp nhân viên", traLoi);
    }
}
