using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiCoSo.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Nhân viên tra cứu hồ sơ người tiêm (mọi cơ sở) theo họ tên, SĐT chủ tài khoản hoặc CCCD.</summary>
public interface ITraCuuHoSoService
{
    /// <summary>Từ khóa rỗng trả danh sách rỗng – không liệt kê toàn bộ hồ sơ người dân.</summary>
    Task<BasePaginationResponse<HoSoTraCuuResponse>> TimKiemAsync(BaseQuery query, CancellationToken ct = default);
}
