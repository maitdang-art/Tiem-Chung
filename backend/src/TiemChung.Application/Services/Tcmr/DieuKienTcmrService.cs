using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.Tcmr;

public class DieuKienTcmrService(ILichTiemRuleEngine ruleEngine) : IDieuKienTcmrService
{
    public async Task<List<MuiCoTheTiemResponse>> MuiCoTheTiemAsync(string maHoSo, DotTiemChung dot, CancellationToken ct = default)
    {
        var ngay = dot.NgayXet();
        var trongDot = dot.DsDotTiemVaccine.Select(v => v.MaVaccine).ToHashSet();
        var canTiem = (await ruleEngine.LichTcmrAsync(maHoSo, ngay, ct))
            .Where(m => (m.TrangThai is TrangThaiMuiDeXuat.DenHan or TrangThaiMuiDeXuat.QuaHan) && trongDot.Contains(m.MaVaccine))
            .DistinctBy(m => m.MaVaccine);

        var ketQua = new List<MuiCoTheTiemResponse>();
        foreach (var m in canTiem)
        {
            // Lịch TCMR cho biết mũi nào đến hạn; kiểm tra thêm độ tuổi tối đa, khoảng cách mũi của chính vắc xin đó
            var kiemTra = await ruleEngine.KiemTraAsync(maHoSo, m.MaVaccine, ngay, ct);
            if (kiemTra.DuocTiem) ketQua.Add(new(m.MaVaccine, m.TenVaccine, kiemTra.MuiThu, m.NgayDuKien, m.TrangThai));
        }
        return ketQua;
    }
}
