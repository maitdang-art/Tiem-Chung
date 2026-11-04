using TiemChung.Application.Common.Ai;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Kho tri thức cho RAG: tìm đoạn tài liệu (TaiLieuAi đang bật) và dòng danh mục vaccine liên quan tới câu hỏi.</summary>
public interface IKhoTriThucService
{
    Task<List<DoanTriThuc>> TimTaiLieuAsync(string cauHoi, int soLuong = 4, CancellationToken ct = default);

    /// <summary>Dòng mô tả vaccine (tên, bệnh phòng, độ tuổi, giá, phác đồ) lấy từ CSDL, liên quan nhất tới câu hỏi.</summary>
    Task<List<string>> TimVaccineAsync(string cauHoi, int soLuong = 4, CancellationToken ct = default);

    /// <summary>Xóa chỉ mục đang lưu trong bộ nhớ – gọi sau khi tài liệu thay đổi.</summary>
    void LamMoi();
}
