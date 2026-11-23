using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Dtos.TroChuyen.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>
/// Chat tư vấn phía người dân. Người đã đăng nhập dùng tài khoản; khách vãng lai được nhận diện bằng
/// <c>maPhienKhach</c> (chuỗi ngẫu nhiên trình duyệt tự sinh) và chỉ truy cập được cuộc trò chuyện của phiên đó.
/// </summary>
public interface ITroChuyenService
{
    Task<CuocTroChuyenResponse> TaoAsync(TaoCuocTroChuyenRequest request, string? maPhienKhach, CancellationToken ct = default);
    Task<List<CuocTroChuyenResponse>> LayCuaToiAsync(string? maPhienKhach, CancellationToken ct = default);
    Task<ChiTietCuocTroChuyenResponse> LayAsync(string maCuocTroChuyen, string? maPhienKhach, CancellationToken ct = default);

    /// <summary>
    /// Lưu tin nhắn; chế độ AI thì trả lời bằng AI, tin "Gặp nhân viên" thì chuyển sang nhân viên,
    /// chế độ nhân viên thì chỉ chuyển tin tới nhân viên (AI không trả lời).
    /// </summary>
    Task<GuiTinNhanResponse> GuiTinNhanAsync(string maCuocTroChuyen, GuiTinNhanRequest request, string? maPhienKhach,
        CancellationToken ct = default);

    /// <summary>Chuyển sang nhân viên tư vấn (bắt buộc đăng nhập).</summary>
    Task<CuocTroChuyenResponse> GapNhanVienAsync(string maCuocTroChuyen, string? maPhienKhach, CancellationToken ct = default);

    Task<CuocTroChuyenResponse> DoiHoSoAsync(string maCuocTroChuyen, DoiHoSoTroChuyenRequest request, string? maPhienKhach,
        CancellationToken ct = default);

    /// <summary>Đánh dấu đã đọc các tin của AI/nhân viên.</summary>
    Task DanhDauDaDocAsync(string maCuocTroChuyen, string? maPhienKhach, CancellationToken ct = default);
}
