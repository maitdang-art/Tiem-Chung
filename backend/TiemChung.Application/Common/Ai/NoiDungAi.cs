using System.Text;

namespace TiemChung.Application.Common.Ai;

/// <summary>Câu chữ cố định và cách ghép prompt hệ thống cho trợ lý AI.</summary>
public static class NoiDungAi
{
    /// <summary>Dùng khi chưa có cấu hình AI nào được bật.</summary>
    public const string MoHinhMacDinh = "claude-opus-5-5";
    public const decimal NhietDoMacDinh = 0.3m;
    public const string PromptMacDinh =
        "Bạn là trợ lý tư vấn tiêm chủng của hệ thống tiêm chủng thành phố Đà Nẵng. Trả lời bằng tiếng Việt, ngắn gọn, dễ hiểu, "
        + "chỉ dựa trên tài liệu và dữ liệu hệ thống được cung cấp. Không chẩn đoán bệnh, không thay thế ý kiến bác sĩ.";

    public const string LoiNhacThamKhao =
        "Thông tin chỉ mang tính tham khảo, không thay thế khám sàng lọc và tư vấn của cán bộ y tế.";
    public const string GhiChuNgoaiTuyen = "(Chế độ ngoại tuyến – chưa cấu hình khóa AI)";
    public const string GhiChuAiGianDoan = "(Trợ lý AI tạm thời không phản hồi – thông tin dưới đây lấy trực tiếp từ tài liệu của hệ thống)";
    public const string TuChoi =
        "Xin lỗi, tôi không thể hỗ trợ nội dung này. Bạn có thể hỏi về vaccine, lịch tiêm, quy trình tiêm chủng "
        + "hoặc bấm «Gặp nhân viên» để được tư vấn trực tiếp.";
    public const string CanDangNhapDeGapNhanVien =
        "Để gặp nhân viên tư vấn, bạn vui lòng đăng nhập (hoặc đăng ký tài khoản) rồi bấm «Gặp nhân viên». "
        + "Trong lúc đó tôi vẫn có thể trả lời các câu hỏi chung về tiêm chủng.";

    private const string QuyTacBatBuoc = """
        ## Quy tắc bắt buộc
        - Chỉ dùng thông tin trong các mục "Tài liệu tham khảo", "Danh mục vaccine" và "Hồ sơ đang được tư vấn" bên dưới. Không bịa số liệu, giá, độ tuổi hay tên vaccine.
        - Lịch tiêm (mũi nào, ngày nào, đến hạn hay quá hạn) CHỈ lấy từ dữ liệu do Rule Engine của hệ thống tính. Tuyệt đối không tự suy ra, thêm hoặc đổi mũi tiêm/ngày tiêm. Nếu không có dữ liệu Rule Engine, nói rõ người dùng cần chọn hồ sơ hoặc hỏi nhân viên.
        - Khi dùng thông tin từ tài liệu, ghi nguồn trong ngoặc vuông, ví dụ [Hướng dẫn tiêm chủng an toàn].
        - Kết quả chỉ mang tính tham khảo; bác sĩ khám sàng lọc tại cơ sở tiêm chủng là người quyết định có tiêm hay không.
        - Có dấu hiệu nặng sau tiêm (sốt cao trên 39°C, co giật, khó thở, tím tái, li bì, phát ban toàn thân…) phải khuyên đến ngay cơ sở y tế gần nhất hoặc gọi 115.
        - Nếu không có thông tin hoặc câu hỏi ngoài phạm vi tiêm chủng, nói rõ và gợi ý bấm nút «Gặp nhân viên».
        - Trình bày ngắn gọn, dùng gạch đầu dòng "-" khi liệt kê, có thể in đậm bằng **...**, không dùng bảng.
        """;

    /// <summary>Ghép prompt của cấu hình AI + quy tắc + dữ liệu thật (RAG + Rule Engine).</summary>
    public static string TaoPromptHeThong(string promptGoc, NguCanhAi nguCanh, DateOnly homNay)
    {
        var sb = new StringBuilder(promptGoc.Trim()).AppendLine().AppendLine();
        sb.AppendLine(QuyTacBatBuoc);
        sb.AppendLine($"Hôm nay là {homNay:dd/MM/yyyy}.").AppendLine();

        sb.AppendLine("## Tài liệu tham khảo");
        if (nguCanh.TriThuc.Count == 0) sb.AppendLine("(Không tìm thấy đoạn tài liệu liên quan.)");
        for (var i = 0; i < nguCanh.TriThuc.Count; i++)
            sb.AppendLine($"[{i + 1}] Nguồn: {nguCanh.TriThuc[i].Nguon}").AppendLine(nguCanh.TriThuc[i].NoiDung).AppendLine();

        if (nguCanh.Vaccine.Count > 0)
        {
            sb.AppendLine().AppendLine("## Danh mục vaccine (dữ liệu hệ thống)");
            foreach (var dong in nguCanh.Vaccine) sb.AppendLine($"- {dong}");
        }

        if (nguCanh.HoSo.Count > 0)
        {
            sb.AppendLine().AppendLine("## Hồ sơ đang được tư vấn (dữ liệu hệ thống, lịch do Rule Engine tính)");
            foreach (var dong in nguCanh.HoSo) sb.AppendLine(dong);
        }
        return sb.ToString().TrimEnd();
    }

    public static string YeuCauGiaiThichLich(string hoTen) =>
        $"""
        Hãy giải thích lịch tiêm của {hoTen} cho phụ huynh/người nhà bằng lời lẽ dễ hiểu:
        1. Mũi nào đang quá hạn hoặc đến hạn, vì sao (dựa vào độ tuổi, khoảng cách với mũi trước, lịch tiêm chủng mở rộng).
        2. Các mũi sắp tới và ngày dự kiến sớm nhất.
        3. Nên làm gì tiếp theo (đặt lịch, mang sổ tiêm, theo dõi sau tiêm).
        Chỉ dùng đúng tên vaccine, số mũi và ngày trong dữ liệu Rule Engine, không thêm mũi hay ngày khác.
        Kết thúc bằng lời nhắc: bác sĩ khám sàng lọc sẽ quyết định việc tiêm.
        """;

    /// <summary>Câu trả lời soạn sẵn từ ngữ cảnh – dùng khi không gọi được LLM (chưa có khóa hoặc lỗi kết nối).</summary>
    public static string SoanTraLoiTuNguCanh(NguCanhAi nguCanh, string ghiChu)
    {
        var sb = new StringBuilder(ghiChu).AppendLine().AppendLine();
        if (nguCanh.TrongRong)
        {
            sb.AppendLine("Xin lỗi, tôi chưa tìm thấy thông tin phù hợp trong tài liệu của hệ thống. Bạn có thể hỏi cụ thể hơn "
                          + "(tên vaccine, độ tuổi, bệnh cần phòng…) hoặc bấm «Gặp nhân viên» để được tư vấn trực tiếp.");
        }
        if (nguCanh.HoSo.Count > 0)
        {
            sb.AppendLine("**Theo dữ liệu hồ sơ và lịch tiêm do hệ thống (Rule Engine) tính:**");
            foreach (var dong in nguCanh.HoSo) sb.AppendLine(dong);
            sb.AppendLine();
        }
        // Câu hỏi nhắc tới vaccine cụ thể thì thông tin vaccine là trọng tâm, tài liệu chỉ bổ sung 1 đoạn
        var hoiVeVaccine = nguCanh.Vaccine.Count > 0;
        if (hoiVeVaccine)
        {
            sb.AppendLine("**Vaccine liên quan:**");
            foreach (var dong in nguCanh.Vaccine.Take(3)) sb.AppendLine($"- {dong}");
            sb.AppendLine();
        }
        if (nguCanh.TriThuc.Count > 0)
        {
            sb.AppendLine("**Thông tin từ tài liệu tham khảo:**");
            foreach (var doan in nguCanh.TriThuc.Take(hoiVeVaccine ? 1 : 2)) sb.AppendLine($"- [{doan.Nguon}] {RutGon(doan.NoiDung, 600)}");
            sb.AppendLine();
        }
        sb.Append(LoiNhacThamKhao);
        return sb.ToString();
    }

    private static string RutGon(string s, int toiDa)
    {
        var motDong = s.Replace('\n', ' ').Trim();
        return motDong.Length <= toiDa ? motDong : motDong[..toiDa].TrimEnd() + "…";
    }
}
