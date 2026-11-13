namespace TiemChung.Application.Dtos.GiaiThichLich;

/// <param name="MaCuocTroChuyen">Gắn kết quả với cuộc trò chuyện đang mở (nếu gọi từ khung chat).</param>
public record TaoGiaiThichLichRequest(string? MaCuocTroChuyen);

/// <summary>Một mũi được gợi ý (đến hạn, quá hạn hoặc mũi kế tiếp) – ngày lấy từ Rule Engine.</summary>
/// <param name="TrangThai">Trạng thái lúc tạo (null với kết quả cũ trong lịch sử).</param>
public record MuiGoiYResponse(
    string MaVaccine, string TenVaccine, bool ThuocTcmr, int MuiThu, DateOnly NgayGoiY, string? TrangThai, string? GhiChu);

/// <summary>Một lần "AI giải thích lịch tiêm": lời giải thích + danh sách mũi đã lưu vào KetQuaGoiYLich.</summary>
public record GiaiThichLichResponse(DateTime NgayTao, string MaHoSo, string? MaCuocTroChuyen, string GiaiThich, List<MuiGoiYResponse> DanhSach);
