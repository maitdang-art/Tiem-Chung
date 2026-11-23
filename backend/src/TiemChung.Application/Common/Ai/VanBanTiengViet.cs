using System.Globalization;
using System.Text;

namespace TiemChung.Application.Common.Ai;

/// <summary>
/// Xử lý văn bản tiếng Việt cho tìm kiếm: bỏ dấu, chữ thường, tách âm tiết (+ cặp âm tiết liền nhau để
/// bắt được từ ghép như "viêm gan", "sốt cao").
/// </summary>
public static class VanBanTiengViet
{
    private static readonly HashSet<string> TuDung =
    [
        "la", "va", "cua", "co", "cho", "khi", "thi", "nhu", "the", "nao", "gi", "toi", "ban", "minh", "em", "anh", "chi",
        "duoc", "trong", "mot", "cac", "nhung", "voi", "de", "nay", "do", "o", "a", "nhe", "vay", "sao", "ha", "hay", "oi",
        "xin", "cam", "on", "u", "ma", "ra", "vao", "len", "di", "lai", "roi", "se", "dang", "muon",
        // từ hỏi / từ đệm hay gặp trong câu hỏi nhưng không mang nội dung tìm kiếm
        "bi", "phai", "lam", "khong", "can", "nen", "neu", "thoi", "hoi", "ai", "nhieu",
    ];

    private static readonly string[] CumGapNhanVien =
    [
        "gap nhan vien", "gap tu van vien", "gap nguoi tu van", "gap nguoi that", "noi chuyen voi nhan vien",
        "chuyen nhan vien", "chat voi nhan vien", "tu van vien",
    ];

    /// <summary>Chữ thường, bỏ dấu (đ → d), thay ký tự không phải chữ/số bằng khoảng trắng, gộp khoảng trắng.</summary>
    public static string ChuanHoa(string? vanBan)
    {
        if (string.IsNullOrWhiteSpace(vanBan)) return string.Empty;
        var sb = new StringBuilder(vanBan.Length);
        var cachTruoc = true;
        foreach (var c in vanBan.ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            var kyTu = c == 'đ' ? 'd' : c;
            if (char.IsLetterOrDigit(kyTu))
            {
                sb.Append(kyTu);
                cachTruoc = false;
            }
            else if (!cachTruoc)
            {
                sb.Append(' ');
                cachTruoc = true;
            }
        }
        return sb.ToString().TrimEnd();
    }

    /// <summary>Từ khóa để chấm điểm: âm tiết (bỏ từ dừng) và cặp âm tiết liền nhau dạng "viem_gan".</summary>
    public static List<string> TachTuKhoa(string? vanBan)
    {
        var amTiet = ChuanHoa(vanBan).Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !TuDung.Contains(t)).ToList();
        var ketQua = new List<string>(amTiet.Count * 2);
        ketQua.AddRange(amTiet);
        for (var i = 1; i < amTiet.Count; i++) ketQua.Add($"{amTiet[i - 1]}_{amTiet[i]}");
        return ketQua;
    }

    /// <summary>
    /// Tin nhắn ngắn kiểu "Gặp nhân viên", "cho tôi gặp tư vấn viên" là yêu cầu chuyển sang nhân viên.
    /// Câu dài (vd. hỏi "sau tiêm có cần gặp nhân viên y tế không?") không tính để tránh chuyển nhầm.
    /// </summary>
    public static bool LaYeuCauGapNhanVien(string? vanBan)
    {
        var s = ChuanHoa(vanBan);
        return s.Length is > 0 and <= 40 && CumGapNhanVien.Any(s.Contains);
    }
}
