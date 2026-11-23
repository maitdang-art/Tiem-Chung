namespace TiemChung.Application.Common.Ai;

/// <summary>Một tin nhắn gửi cho LLM. <see cref="VaiTro"/> là <see cref="NguoiDung"/> hoặc <see cref="TroLy"/>.</summary>
public record AiTinNhan(string VaiTro, string NoiDung)
{
    public const string NguoiDung = "user";
    public const string TroLy = "assistant";
}

/// <summary>Một đoạn tài liệu tìm được trong kho tri thức (RAG).</summary>
public record DoanTriThuc(string Nguon, string NoiDung, double Diem);

/// <summary>
/// Dữ liệu thật đưa cho AI: đoạn tài liệu liên quan, dòng danh mục vaccine, thông tin hồ sơ + lịch do Rule Engine tính.
/// Đã được chèn sẵn vào prompt hệ thống; truyền riêng để bản ngoại tuyến tự soạn câu trả lời.
/// </summary>
public record NguCanhAi(IReadOnlyList<DoanTriThuc> TriThuc, IReadOnlyList<string> Vaccine, IReadOnlyList<string> HoSo)
{
    public static readonly NguCanhAi Rong = new([], [], []);
    public bool TrongRong => TriThuc.Count == 0 && Vaccine.Count == 0 && HoSo.Count == 0;
}

/// <param name="MoHinh">Mã mô hình lấy từ cấu hình AI đang dùng (vd. claude-sonnet-5-5).</param>
/// <param name="NhietDo">Nhiệt độ trong cấu hình (nhà cung cấp có thể bỏ qua nếu API không hỗ trợ).</param>
/// <param name="PromptHeThong">Prompt hệ thống đã gồm quy tắc + ngữ cảnh.</param>
/// <param name="TinNhan">Hội thoại, xen kẽ người dùng/trợ lý, tin cuối là của người dùng.</param>
public record AiYeuCau(string MoHinh, decimal NhietDo, string PromptHeThong, IReadOnlyList<AiTinNhan> TinNhan, NguCanhAi NguCanh);
