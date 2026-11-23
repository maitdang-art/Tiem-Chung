using Microsoft.Extensions.Options;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Storage;

public class StorageOptions
{
    public const string Section = "Storage";

    /// <summary>Thư mục gốc lưu file (tuyệt đối hoặc tương đối với thư mục chạy). Được phục vụ tĩnh tại /uploads.</summary>
    public string ThuMucGoc { get; set; } = "uploads";
}

/// <summary>Lưu file trên ổ đĩa máy chủ. Đường dẫn lưu CSDL có dạng "uploads/&lt;thư mục&gt;/&lt;tên&gt;".</summary>
public class LocalFileStorage(IOptions<StorageOptions> options) : IFileStorage
{
    private const string TienTo = "uploads/";
    private readonly string _goc = Path.GetFullPath(options.Value.ThuMucGoc);

    public async Task<string> LuuAsync(string thuMuc, string tenTep, Stream noiDung, CancellationToken ct = default)
    {
        var duoi = Path.GetExtension(tenTep).ToLowerInvariant();
        var ten = $"{Guid.NewGuid():N}{duoi}";
        var dir = Path.Combine(_goc, thuMuc);
        Directory.CreateDirectory(dir);

        await using var fs = File.Create(Path.Combine(dir, ten));
        await noiDung.CopyToAsync(fs, ct);
        return $"{TienTo}{thuMuc}/{ten}";
    }

    public async Task<string?> DocVanBanAsync(string duongDan, CancellationToken ct = default)
    {
        var path = DuongDanTuyetDoi(duongDan);
        return File.Exists(path) ? await File.ReadAllTextAsync(path, ct) : null;
    }

    public void Xoa(string duongDan)
    {
        var path = DuongDanTuyetDoi(duongDan);
        if (File.Exists(path)) File.Delete(path);
    }

    private string DuongDanTuyetDoi(string duongDan)
    {
        var tuongDoi = duongDan.StartsWith(TienTo) ? duongDan[TienTo.Length..] : duongDan;
        var path = Path.GetFullPath(Path.Combine(_goc, tuongDoi));
        // Chặn path traversal (../../)
        if (!path.StartsWith(_goc, StringComparison.OrdinalIgnoreCase)) throw new BadRequestException("Đường dẫn tệp không hợp lệ.");
        return path;
    }
}
