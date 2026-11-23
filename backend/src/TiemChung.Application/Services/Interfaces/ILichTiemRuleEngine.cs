using TiemChung.Application.Dtos.LichTiem.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>
/// Rule Engine lịch tiêm: áp dụng quy tắc cố định (lịch TCMR quốc gia, phác đồ của từng vaccine, độ tuổi)
/// lên dữ liệu thật (ngày sinh, lịch sử tiêm). Kết quả là căn cứ để đặt lịch, mời tiêm TCMR và để AI giải thích —
/// AI không tự quyết định lịch tiêm.
/// </summary>
public interface ILichTiemRuleEngine
{
    /// <summary>Toàn bộ lịch TCMR của một hồ sơ: mũi nào đã tiêm, đến hạn, quá hạn, chưa đến hạn.</summary>
    Task<List<MuiTiemDeXuatResponse>> LichTcmrAsync(string maHoSo, DateOnly? taiNgay = null, CancellationToken ct = default);

    /// <summary>Mũi kế tiếp của từng vaccine dịch vụ mà hồ sơ đã tiêm dở (chưa hết phác đồ).</summary>
    Task<List<MuiTiemDeXuatResponse>> MuiTiepTheoDichVuAsync(string maHoSo, DateOnly? taiNgay = null, CancellationToken ct = default);

    /// <summary>Kiểm tra độ tuổi, khoảng cách mũi, số mũi tối đa trước khi cho đặt lịch/tiêm.</summary>
    Task<KiemTraTiemResponse> KiemTraAsync(string maHoSo, string maVaccine, DateOnly ngayTiem, CancellationToken ct = default);

    /// <summary>Ngày hẹn mũi tiếp theo sau khi tiêm mũi <paramref name="muiVuaTiem"/> (null nếu đã hết phác đồ).</summary>
    Task<DateOnly?> TinhNgayHenMuiTiepAsync(string maVaccine, int muiVuaTiem, DateOnly ngayTiem, DateOnly ngaySinh,
        CancellationToken ct = default);
}
