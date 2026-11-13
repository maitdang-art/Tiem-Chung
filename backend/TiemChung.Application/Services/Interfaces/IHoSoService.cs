using TiemChung.Application.Dtos.HoSo.Requests;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.LichTiem.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Hồ sơ người được tiêm của tài khoản đang đăng nhập (bản thân, con, cha mẹ…).</summary>
public interface IHoSoService
{
    Task<List<HoSoResponse>> LayCuaToiAsync(CancellationToken ct = default);
    Task<HoSoResponse> LayAsync(string maHoSo, CancellationToken ct = default);
    Task<string> TaoAsync(LuuHoSoRequest request, CancellationToken ct = default);
    Task CapNhatAsync(string maHoSo, LuuHoSoRequest request, CancellationToken ct = default);
    Task XoaAsync(string maHoSo, CancellationToken ct = default);

    /// <summary>Nhận hồ sơ đã tạo tại quầy (chưa có tài khoản) về tài khoản hiện tại – giữ nguyên toàn bộ sổ tiêm.</summary>
    Task<string> LienKetAsync(LienKetHoSoRequest request, CancellationToken ct = default);

    /// <summary>Sổ tiêm chủng điện tử: các mũi đã tiêm, mới nhất trước.</summary>
    Task<List<MuiDaTiemResponse>> SoTiemAsync(string maHoSo, CancellationToken ct = default);

    /// <summary>Lịch tiêm đề xuất do Rule Engine tính: lịch TCMR + mũi tiếp theo của vaccine dịch vụ đang tiêm dở.</summary>
    Task<List<MuiTiemDeXuatResponse>> LichDeXuatAsync(string maHoSo, CancellationToken ct = default);

    /// <summary>Báo 404 nếu hồ sơ không thuộc tài khoản hiện tại (nhân viên/quản trị được xem mọi hồ sơ).</summary>
    Task KiemTraQuyenAsync(string maHoSo, CancellationToken ct = default);
}
