using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Người dân xem đợt TCMR và đăng ký/hủy đăng ký tham gia (phiếu miễn phí, không cần duyệt).</summary>
public interface IDangKyTcmrService
{
    /// <summary>Đợt sắp diễn ra/đang diễn ra kèm số chỗ còn lại (công khai).</summary>
    Task<List<DotTiemResponse>> LayDotDangMoAsync(CancellationToken ct = default);

    /// <summary>Từng hồ sơ của tôi với đợt: mũi tiêm được, phiếu đã đăng ký, lý do không đủ điều kiện.</summary>
    Task<List<HoSoTrongDotResponse>> LayHoSoTrongDotAsync(string maDot, CancellationToken ct = default);

    Task<KetQuaDangKyTcmrResponse> DangKyAsync(string maDot, DangKyDotRequest request, CancellationToken ct = default);

    /// <summary>Hủy phiếu TCMR của tôi trước ngày diễn ra đợt.</summary>
    Task HuyAsync(string maPhieu, HuyDangKyRequest request, CancellationToken ct = default);
}
