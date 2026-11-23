using System.Text;

namespace TiemChung.Application.Common.Ai;

/// <summary>
/// Chỉ mục tìm kiếm của kho tri thức (phần "R" trong RAG): cắt tài liệu thành đoạn ngắn theo tiêu đề/đoạn văn,
/// chấm điểm đoạn theo độ trùng từ khóa tiếng Việt không dấu bằng công thức BM25. Bất biến sau khi tạo – an toàn khi dùng chung.
/// </summary>
public sealed class ChiMucTriThuc
{
    public const int DoDaiDoanMacDinh = 900;
    private const double K1 = 1.2;
    private const double B = 0.75;

    private sealed record Doan(string Nguon, string NoiDung, Dictionary<string, int> TanSo, int SoTu);

    private readonly List<Doan> _doan;
    private readonly Dictionary<string, int> _soDoanChua;
    private readonly double _soTuTrungBinh;

    private ChiMucTriThuc(List<Doan> doan)
    {
        _doan = doan;
        _soDoanChua = doan.SelectMany(d => d.TanSo.Keys).GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count());
        _soTuTrungBinh = doan.Count == 0 ? 1 : Math.Max(1, doan.Average(d => d.SoTu));
    }

    public static readonly ChiMucTriThuc Rong = new([]);

    public int SoDoan => _doan.Count;

    /// <param name="taiLieu">Tên nguồn (hiển thị khi trích dẫn) và nội dung văn bản.</param>
    /// <param name="catDoan">false: mỗi tài liệu là một đoạn (dùng cho dòng danh mục vaccine).</param>
    public static ChiMucTriThuc Tao(IEnumerable<(string Nguon, string NoiDung)> taiLieu, bool catDoan = true)
    {
        var doan = new List<Doan>();
        foreach (var (nguon, noiDung) in taiLieu)
        {
            var cacDoan = catDoan ? CatDoan(noiDung) : [noiDung.Trim()];
            foreach (var d in cacDoan.Where(d => d.Length > 0))
            {
                // Tên tài liệu cũng được tính từ khóa để câu hỏi nhắc tới tên tài liệu vẫn tìm ra.
                // Dòng tiêu đề (với tài liệu hỏi–đáp chính là câu hỏi) được tính thêm một lần để nặng ký hơn thân đoạn.
                var xuongDong = d.IndexOf('\n');
                var tieuDe = catDoan && xuongDong > 0 ? d[..xuongDong] : "";
                var tuKhoa = VanBanTiengViet.TachTuKhoa($"{nguon} {tieuDe} {d}");
                if (tuKhoa.Count == 0) continue;
                var tanSo = tuKhoa.GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count());
                doan.Add(new Doan(nguon, d, tanSo, tuKhoa.Count));
            }
        }
        return new ChiMucTriThuc(doan);
    }

    /// <summary>Các đoạn có điểm &gt; 0, điểm cao trước.</summary>
    public List<DoanTriThuc> TimKiem(string? cauHoi, int soLuong)
    {
        var tuHoi = VanBanTiengViet.TachTuKhoa(cauHoi).Distinct().ToList();
        if (tuHoi.Count == 0 || _doan.Count == 0) return [];

        return _doan
            .Select(d => (Doan: d, Diem: ChamDiem(d, tuHoi)))
            .Where(x => x.Diem > 0)
            .OrderByDescending(x => x.Diem)
            .Take(soLuong)
            .Select(x => new DoanTriThuc(x.Doan.Nguon, x.Doan.NoiDung, Math.Round(x.Diem, 3)))
            .ToList();
    }

    private double ChamDiem(Doan doan, List<string> tuHoi)
    {
        double diem = 0;
        foreach (var tu in tuHoi)
        {
            if (!doan.TanSo.TryGetValue(tu, out var f)) continue;
            var n = _soDoanChua[tu];
            var idf = Math.Log(1 + (_doan.Count - n + 0.5) / (n + 0.5));
            diem += idf * f * (K1 + 1) / (f + K1 * (1 - B + B * doan.SoTu / _soTuTrungBinh));
        }
        return diem;
    }

    /// <summary>
    /// Cắt văn bản (txt/markdown) thành đoạn ≤ <paramref name="doDaiToiDa"/> ký tự. Mỗi tiêu đề markdown mở một đoạn mới
    /// và được lặp lại ở đầu các đoạn con để đoạn nào cũng đủ ngữ cảnh.
    /// </summary>
    public static List<string> CatDoan(string noiDung, int doDaiToiDa = DoDaiDoanMacDinh)
    {
        var ketQua = new List<string>();
        string? tieuDe = null;
        var hienTai = new StringBuilder();

        void Dong()
        {
            var than = hienTai.ToString().Trim();
            hienTai.Clear();
            if (than.Length > 0) ketQua.Add(tieuDe is null ? than : $"{tieuDe}\n{than}");
        }

        foreach (var doanVan in TachDoanVan(noiDung))
        {
            if (doanVan.StartsWith('#'))
            {
                Dong();
                tieuDe = doanVan.TrimStart('#').Trim();
                continue;
            }
            foreach (var manh in CatDoanDai(doanVan, doDaiToiDa))
            {
                if (hienTai.Length > 0 && hienTai.Length + manh.Length + 1 > doDaiToiDa) Dong();
                if (hienTai.Length > 0) hienTai.Append('\n');
                hienTai.Append(manh);
            }
        }
        Dong();
        // Tài liệu chỉ có tiêu đề vẫn giữ lại tiêu đề cuối
        if (ketQua.Count == 0 && tieuDe is not null) ketQua.Add(tieuDe);
        return ketQua;
    }

    /// <summary>Đoạn văn = các dòng liền nhau; dòng trống hoặc dòng tiêu đề "#" ngắt đoạn.</summary>
    private static IEnumerable<string> TachDoanVan(string noiDung)
    {
        var doan = new StringBuilder();
        foreach (var dongGoc in noiDung.Replace("\r\n", "\n").Split('\n'))
        {
            var dong = dongGoc.TrimEnd();
            if (dong.TrimStart().StartsWith('#'))
            {
                if (doan.Length > 0) yield return doan.ToString();
                doan.Clear();
                yield return dong.Trim();
            }
            else if (string.IsNullOrWhiteSpace(dong))
            {
                if (doan.Length > 0) yield return doan.ToString();
                doan.Clear();
            }
            else
            {
                if (doan.Length > 0) doan.Append('\n');
                doan.Append(dong);
            }
        }
        if (doan.Length > 0) yield return doan.ToString();
    }

    /// <summary>Đoạn văn quá dài: cắt ở ranh giới câu (". ") hoặc khoảng trắng gần nhất.</summary>
    private static IEnumerable<string> CatDoanDai(string doanVan, int doDaiToiDa)
    {
        var conLai = doanVan.Trim();
        while (conLai.Length > doDaiToiDa)
        {
            var cat = conLai.LastIndexOf(". ", doDaiToiDa, StringComparison.Ordinal);
            if (cat < doDaiToiDa / 2) cat = conLai.LastIndexOf(' ', doDaiToiDa);
            if (cat <= 0) cat = doDaiToiDa - 1;
            yield return conLai[..(cat + 1)].Trim();
            conLai = conLai[(cat + 1)..].Trim();
        }
        if (conLai.Length > 0) yield return conLai;
    }
}
