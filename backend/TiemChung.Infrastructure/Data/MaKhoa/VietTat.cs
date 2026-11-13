using System.Globalization;
using System.Text;

namespace TiemChung.Infrastructure.Data.MaKhoa;

/// <summary>Chuyển tên tiếng Việt thành đoạn mã: in hoa, không dấu, chỉ chữ và số.</summary>
internal static class VietTat
{
    /// <summary>"Sởi" → "SOI", "Đà Nẵng" → "DANANG".</summary>
    public static string KhongDau(string vanBan)
    {
        var sb = new StringBuilder(vanBan.Length);
        foreach (var c in vanBan.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            var kyTu = c is 'đ' or 'Đ' ? 'D' : char.ToUpperInvariant(c);
            if (char.IsAsciiLetterOrDigit(kyTu)) sb.Append(kyTu);
        }
        return sb.ToString();
    }

    /// <summary>Chữ cái đầu mỗi từ: "Viêm gan B" → "VGB", "Hải Châu" → "HC".</summary>
    public static string ChuCaiDau(string vanBan) =>
        string.Concat(Tu(vanBan).Select(t => t[0]));

    /// <summary>
    /// Mã ngắn của một tên: nhiều từ → chữ cái đầu ("Bạch hầu" → "BH");
    /// một từ → giữ nguyên nếu ≤ 4 ký tự ("Sởi" → "SOI", "IVAC" → "IVAC"), dài hơn thì lấy 3 ký tự đầu ("Rubella" → "RUB").
    /// </summary>
    public static string MaNgan(string vanBan)
    {
        var tu = Tu(vanBan).ToList();
        if (tu.Count == 0) return "X";
        if (tu.Count > 1) return string.Concat(tu.Select(t => t[0]));
        return tu[0].Length <= 4 ? tu[0] : tu[0][..3];
    }

    /// <summary>Mã hãng: lấy từ đầu tiên của tên ("Sanofi Pasteur" → "SAN", "GSK" → "GSK").</summary>
    public static string MaHang(string tenHang)
    {
        var tuDau = Tu(tenHang).FirstOrDefault() ?? "X";
        return tuDau.Length <= 4 ? tuDau : tuDau[..3];
    }

    private static IEnumerable<string> Tu(string vanBan) =>
        vanBan.Split([' ', '-', '–', '(', ')', ',', '.'], StringSplitOptions.RemoveEmptyEntries)
            .Select(KhongDau).Where(t => t.Length > 0);
}
