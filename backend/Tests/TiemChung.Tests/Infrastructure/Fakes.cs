using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Tests.Infrastructure;

public class FakeCurrentUser : ICurrentUser
{
    public string? MaTaiKhoan { get; set; }
    public string? VaiTro { get; set; }
    public string? MaCoSo { get; set; }

    public void DangNhap(string maTaiKhoan, string vaiTro, string? maCoSo = null)
    {
        MaTaiKhoan = maTaiKhoan;
        VaiTro = vaiTro;
        MaCoSo = maCoSo;
    }
}

public class FakeRealtimeNotifier : IRealtimeNotifier
{
    public List<(string Nhom, string SuKien, object DuLieu)> DaGui { get; } = [];

    public Task GuiChoTaiKhoanAsync(string maTaiKhoan, string suKien, object duLieu)
    {
        DaGui.Add((NhomRealtime.TaiKhoan(maTaiKhoan), suKien, duLieu));
        return Task.CompletedTask;
    }

    public Task GuiChoNhomAsync(string nhom, string suKien, object duLieu)
    {
        DaGui.Add((nhom, suKien, duLieu));
        return Task.CompletedTask;
    }
}

public class FakeEmailSender : IEmailSender
{
    public List<(string Den, string TieuDe, string NoiDung)> DaGui { get; } = [];

    public bool DaCauHinh { get; set; } = true;

    /// <summary>Đặt để giả lập SMTP lỗi: mọi lần gửi ném exception này.</summary>
    public Exception? LoiKhiGui { get; set; }

    public Task GuiAsync(string den, string tieuDe, string noiDung, CancellationToken ct = default)
    {
        if (LoiKhiGui is not null) throw LoiKhiGui;
        DaGui.Add((den, tieuDe, noiDung));
        return Task.CompletedTask;
    }
}

public class FakeTinHieuGuiEmail : ITinHieuGuiEmail
{
    public int SoLanBao { get; private set; }

    public void BaoCoEmailMoi() => SoLanBao++;

    public Task ChoAsync(TimeSpan toiDa, CancellationToken ct) => Task.CompletedTask;
}

public class FakeFileStorage : IFileStorage
{
    public Dictionary<string, string> Tep { get; } = [];

    public async Task<string> LuuAsync(string thuMuc, string tenTep, Stream noiDung, CancellationToken ct = default)
    {
        var path = $"uploads/{thuMuc}/{Guid.NewGuid():N}{Path.GetExtension(tenTep)}";
        Tep[path] = await new StreamReader(noiDung).ReadToEndAsync(ct);
        return path;
    }

    public Task<string?> DocVanBanAsync(string duongDan, CancellationToken ct = default) =>
        Task.FromResult(Tep.GetValueOrDefault(duongDan));

    public void Xoa(string duongDan) => Tep.Remove(duongDan);
}
