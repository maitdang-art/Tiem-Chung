using TiemChung.Application.Dtos.GiaiThichLich;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>
/// "AI tra cứu &amp; giải thích lịch tiêm" (mở rộng của Quản lý hồ sơ): Rule Engine tính lịch, AI chỉ diễn giải;
/// mỗi mũi gợi ý được lưu thành một dòng KetQuaGoiYLich.
/// </summary>
public interface IGiaiThichLichService
{
    Task<GiaiThichLichResponse> TaoAsync(string maHoSo, TaoGiaiThichLichRequest request, CancellationToken ct = default);

    /// <summary>Các lần giải thích trước, mới nhất trước.</summary>
    Task<List<GiaiThichLichResponse>> LayLichSuAsync(string maHoSo, CancellationToken ct = default);
}
