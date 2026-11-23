using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.LichTiem;

namespace TiemChung.Application.Services.TroChuyen;

public class TroLyAiService(
    IAppDbContext db, IKhoTriThucService khoTriThuc, ILichTiemRuleEngine ruleEngine, IAiChatProvider aiProvider) : ITroLyAiService
{
    private record CauHinh(string MoHinhAi, string PromptHeThong, decimal NhietDo);

    public async Task<string> TraLoiAsync(string? maHoSo, IReadOnlyList<AiTinNhan> hoiThoai, CancellationToken ct = default)
    {
        var cauHoi = hoiThoai.LastOrDefault(t => t.VaiTro == AiTinNhan.NguoiDung)?.NoiDung ?? string.Empty;

        List<string> hoSo = [];
        if (maHoSo is { } ma)
            hoSo = NguCanhLichTiem.MoTa(await LayHoSoAsync(ma, ct), await LichAsync(ma, ct), GioVietNam.Today);
        var nguCanh = new NguCanhAi(
            await khoTriThuc.TimTaiLieuAsync(cauHoi, ct: ct),
            await khoTriThuc.TimVaccineAsync(cauHoi, ct: ct),
            hoSo);
        return await GoiAiAsync(nguCanh, hoiThoai, ct);
    }

    public async Task<string> GiaiThichLichAsync(string maHoSo, IReadOnlyList<MuiTiemDeXuatResponse> lich, CancellationToken ct = default)
    {
        var hoSo = await LayHoSoAsync(maHoSo, ct);
        // Tìm tài liệu theo tên các vaccine cần tiêm để AI có thêm thông tin giải thích (bệnh phòng, phản ứng…)
        var tuKhoa = string.Join(" ", NguCanhLichTiem.ChonMuiGoiY(lich).Select(m => m.TenVaccine)) + " lịch tiêm chủng quá hạn tiêm bù";
        var nguCanh = new NguCanhAi(
            await khoTriThuc.TimTaiLieuAsync(tuKhoa, 3, ct), [], NguCanhLichTiem.MoTa(hoSo, lich, GioVietNam.Today));
        return await GoiAiAsync(nguCanh, [new AiTinNhan(AiTinNhan.NguoiDung, NoiDungAi.YeuCauGiaiThichLich(hoSo.HoTen))], ct);
    }

    private async Task<string> GoiAiAsync(NguCanhAi nguCanh, IReadOnlyList<AiTinNhan> hoiThoai, CancellationToken ct)
    {
        var cauHinh = await CauHinhDangDungAsync(ct);
        var prompt = NoiDungAi.TaoPromptHeThong(cauHinh.PromptHeThong, nguCanh, GioVietNam.Today);
        var traLoi = await aiProvider.TraLoiAsync(new AiYeuCau(cauHinh.MoHinhAi, cauHinh.NhietDo, prompt, hoiThoai, nguCanh), ct);
        return string.IsNullOrWhiteSpace(traLoi) ? NoiDungAi.SoanTraLoiTuNguCanh(nguCanh, NoiDungAi.GhiChuAiGianDoan) : traLoi.Trim();
    }

    private async Task<CauHinh> CauHinhDangDungAsync(CancellationToken ct) =>
        await db.CauHinhAi.Where(c => c.DangSuDung).OrderByDescending(c => c.NgayCapNhat)
            .Select(c => new CauHinh(c.MoHinhAi, c.PromptHeThong, c.NhietDo))
            .FirstOrDefaultAsync(ct)
        ?? new CauHinh(NoiDungAi.MoHinhMacDinh, NoiDungAi.PromptMacDinh, NoiDungAi.NhietDoMacDinh);

    private async Task<List<MuiTiemDeXuatResponse>> LichAsync(string maHoSo, CancellationToken ct) =>
    [
        .. await ruleEngine.LichTcmrAsync(maHoSo, ct: ct),
        .. await ruleEngine.MuiTiepTheoDichVuAsync(maHoSo, ct: ct),
    ];

    private async Task<ThongTinHoSoAi> LayHoSoAsync(string maHoSo, CancellationToken ct) =>
        await db.HoSoBenhNhan.Where(h => h.MaHoSo == maHoSo)
            .Select(h => new ThongTinHoSoAi(h.HoTen, h.NgaySinh, h.GioiTinh, h.TienSuBenh, h.DiUng))
            .FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Không tìm thấy hồ sơ người tiêm.");
}
