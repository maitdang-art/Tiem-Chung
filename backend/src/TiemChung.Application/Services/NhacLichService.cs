using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.NhacLich.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services;

public class NhacLichService(IAppDbContext db, IThongBaoService thongBaoService) : INhacLichService
{
    public async Task<KetQuaNhacLichResponse> ChayAsync(CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var lichHen = await NhacLichHenAsync(homNay.AddDays(1), ct);
        var muiTiep = await NhacMuiTiepAsync(homNay, ct);
        return new KetQuaNhacLichResponse(lichHen, muiTiep);
    }

    /// <summary>Phiếu đã duyệt hẹn tiêm vào <paramref name="ngayMai"/> (khung giờ dịch vụ hoặc ngày bắt đầu đợt TCMR).</summary>
    private async Task<int> NhacLichHenAsync(DateOnly ngayMai, CancellationToken ct)
    {
        var phieu = await db.PhieuDangKy
            .Where(p => p.TrangThai == TrangThaiPhieu.DaDatLich
                        && ((p.KhungGio != null && p.KhungGio.Ngay == ngayMai)
                            || (p.Dot != null && p.Dot.NgayBatDau == ngayMai && TcmrConstants.TrangThaiDotMo.Contains(p.Dot.TrangThai)))
                        && !p.DsThongBao.Any(t => t.LoaiThongBao == LoaiThongBao.NhacLichTiem
                                                  && t.TieuDe.StartsWith(TcmrConstants.TieuDeNhacLichHen)))
            .Select(p => new
            {
                p.MaPhieu, p.MaTaiKhoan, p.MaDot, p.SoDon, p.HoSo.HoTen, p.CoSo.TenCoSo, p.CoSo.DiaChi,
                Gio = p.KhungGio != null ? p.KhungGio.GioBatDau : p.Dot!.GioBatDau,
                Vaccine = p.DsChiTietPhieuDangKy.Where(c => c.TrangThai != TrangThaiChiTiet.DaHuy).Select(c => c.Vaccine.TenVaccine).ToList(),
            })
            .ToListAsync(ct);

        var thongBao = phieu.Select(p => new TaoThongBaoRequest(
            p.MaTaiKhoan, $"{TcmrConstants.TieuDeNhacLichHen} – {p.HoTen}",
            $"{p.HoTen} có lịch tiêm lúc {p.Gio:HH:mm} ngày {ngayMai:dd/MM/yyyy} tại {p.TenCoSo} ({p.DiaChi}): "
            + $"{string.Join(", ", p.Vaccine)}. Phiếu {p.SoDon}. Vui lòng đến đúng giờ và mang theo sổ tiêm chủng.",
            LoaiThongBao.NhacLichTiem, p.MaPhieu, p.MaDot)).ToList();
        return await GuiAsync(thongBao, ct);
    }

    /// <summary>Mũi đã tiêm có ngày hẹn mũi tiếp trong vài ngày tới mà chưa tiêm mũi sau.</summary>
    private async Task<int> NhacMuiTiepAsync(DateOnly homNay, CancellationToken ct)
    {
        var denNgay = homNay.AddDays(TcmrConstants.SoNgayNhacTruocMuiTiep);
        var hen = await db.LichSuTiem
            .Where(l => l.NgayHenMuiTiep >= homNay && l.NgayHenMuiTiep <= denNgay
                        && !db.LichSuTiem.Any(s => s.MaHoSo == l.MaHoSo && s.MaVaccine == l.MaVaccine && s.MuiThu > l.MuiThu))
            .Select(l => new
            {
                l.ChiTiet.MaPhieu, l.HoSo.MaTaiKhoan, l.HoSo.HoTen, l.Vaccine.TenVaccine, MuiTiep = l.MuiThu + 1,
                NgayHen = l.NgayHenMuiTiep!.Value,
            })
            .ToListAsync(ct);
        if (hen.Count == 0) return 0;

        // Mỗi mũi đã tiêm (1 chi tiết phiếu ứng với 1 vắc xin) chỉ nhắc 1 lần: so theo (phiếu, tiêu đề chứa mũi + vắc xin)
        var maPhieu = hen.Select(h => (string?)h.MaPhieu).Distinct().ToList();
        var daNhac = (await db.ThongBao
                .Where(t => maPhieu.Contains(t.MaPhieu) && t.LoaiThongBao == LoaiThongBao.NhacLichTiem)
                .Select(t => new { t.MaPhieu, t.TieuDe })
                .ToListAsync(ct))
            .Select(t => (t.MaPhieu, t.TieuDe)).ToHashSet();

        var thongBao = hen
            .Select(h => new TaoThongBaoRequest(
                h.MaTaiKhoan, $"{TcmrConstants.TieuDeNhacMuiTiep} mũi {h.MuiTiep} – {h.TenVaccine}",
                $"{h.HoTen} sắp đến hẹn tiêm mũi {h.MuiTiep} {h.TenVaccine} vào ngày {h.NgayHen:dd/MM/yyyy}. "
                + "Vui lòng đặt lịch tiêm hoặc đăng ký đợt tiêm chủng mở rộng phù hợp để tiêm đúng hẹn.",
                LoaiThongBao.NhacLichTiem, h.MaPhieu))
            .Where(t => !daNhac.Contains((t.MaPhieu, t.TieuDe)))
            .ToList();
        return await GuiAsync(thongBao, ct);
    }

    private async Task<int> GuiAsync(List<TaoThongBaoRequest> thongBao, CancellationToken ct) =>
        thongBao.Count == 0 ? 0 : await thongBaoService.TaoNhieuAsync(thongBao, ct);
}
