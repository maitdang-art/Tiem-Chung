using System.Reflection;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Infrastructure.Ai;

/// <summary>Tài liệu mẫu nhúng trong assembly (thư mục Ai/TaiLieuMau) – không phụ thuộc thư mục chạy.</summary>
public class KhoTaiLieuMau : IKhoTaiLieuMau
{
    private static readonly (string Ten, string Loai, string Tep)[] DanhSach =
    [
        ("Hướng dẫn tiêm chủng an toàn", LoaiTaiLieuAi.HuongDanYKhoa, "huong-dan-tiem-chung.md"),
        ("Câu hỏi thường gặp về tiêm chủng", LoaiTaiLieuAi.CauHoiThuongGap, "cau-hoi-thuong-gap.md"),
    ];

    private static readonly Lazy<IReadOnlyList<TaiLieuMau>> TaiLieu = new(Doc);

    public IReadOnlyList<TaiLieuMau> LayDanhSach() => TaiLieu.Value;

    private static IReadOnlyList<TaiLieuMau> Doc()
    {
        var assembly = Assembly.GetExecutingAssembly();
        return DanhSach.Select(t =>
        {
            using var stream = assembly.GetManifestResourceStream($"TaiLieuMau/{t.Tep}")
                               ?? throw new InvalidOperationException($"Thiếu tài liệu mẫu nhúng: {t.Tep}");
            using var reader = new StreamReader(stream);
            return new TaiLieuMau(t.Ten, t.Loai, t.Tep, reader.ReadToEnd());
        }).ToList();
    }
}
