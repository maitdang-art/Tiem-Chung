using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services;

public class LichTiemRuleEngine(IAppDbContext db) : ILichTiemRuleEngine
{
    /// <summary>Đến hạn quá số ngày này mà chưa tiêm thì coi là quá hạn.</summary>
    private const int SoNgayCoiLaQuaHan = 30;

    /// <param name="LaTcmr">Vaccine của chương trình TCMR (chỉ tính cho đúng loạt mũi của chính nó).</param>
    private record MuiDaTiem(string MaVaccine, DateOnly Ngay, HashSet<string> Benh, bool LaTcmr);

    public async Task<List<MuiTiemDeXuatResponse>> LichTcmrAsync(string maHoSo, DateOnly? taiNgay = null, CancellationToken ct = default)
    {
        var ngay = taiNgay ?? GioVietNam.Today;
        var ngaySinh = await NgaySinhAsync(maHoSo, ct);
        var daTiem = await LichSuAsync(maHoSo, ct);
        var benhCua = await BenhTheoVaccineAsync(ct);

        var lich = await db.LichTiemChuongTrinh
            .Where(l => l.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr && l.ChuongTrinh.TrangThai)
            .OrderBy(l => l.DoTuoiThang).ThenBy(l => l.Vaccine.TenVaccine).ThenBy(l => l.MuiThu)
            .Select(l => new { l.MaVaccine, l.Vaccine.TenVaccine, l.MuiThu, l.DoTuoiThang, l.GhiChu })
            .ToListAsync(ct);
        var phacDo = await KhoangCachTheoMuiAsync(lich.Select(l => l.MaVaccine), ct);
        // Tuổi bắt đầu của mỗi loạt mũi (mỗi vaccine trong lịch TCMR là một loạt riêng)
        var tuoiBatDau = lich.GroupBy(l => l.MaVaccine).ToDictionary(g => g.Key, g => g.Min(l => l.DoTuoiThang));

        var ketQua = new List<MuiTiemDeXuatResponse>();
        foreach (var l in lich)
        {
            var cacMui = daTiem
                .Where(d => d.MaVaccine == l.MaVaccine
                            || ThayTheDuoc(d, benhCua.GetValueOrDefault(l.MaVaccine, []), tuoiBatDau[l.MaVaccine], ngaySinh))
                .OrderBy(d => d.Ngay).ToList();

            if (cacMui.Count >= l.MuiThu)
            {
                ketQua.Add(new(l.MaVaccine, l.TenVaccine, true, l.MuiThu, l.DoTuoiThang, cacMui[l.MuiThu - 1].Ngay,
                    TrangThaiMuiDeXuat.DaTiem, l.GhiChu));
                continue;
            }

            var duTuoi = ngaySinh.AddMonths(l.DoTuoiThang);
            var duKhoangCach = l.MuiThu > 1 && cacMui.Count == l.MuiThu - 1
                ? cacMui[^1].Ngay.AddDays(phacDo.GetValueOrDefault((l.MaVaccine, l.MuiThu), 30))
                : duTuoi;
            var duKien = Max(duTuoi, duKhoangCach);
            // Chưa tiêm mũi trước thì mũi này chưa thể đến hạn
            var thieuMuiTruoc = cacMui.Count < l.MuiThu - 1;

            var trangThai = thieuMuiTruoc || duKien > ngay ? TrangThaiMuiDeXuat.ChuaDenHan
                : duKien.AddDays(SoNgayCoiLaQuaHan) < ngay ? TrangThaiMuiDeXuat.QuaHan
                : TrangThaiMuiDeXuat.DenHan;
            ketQua.Add(new(l.MaVaccine, l.TenVaccine, true, l.MuiThu, l.DoTuoiThang, duKien, trangThai, l.GhiChu));
        }
        return ketQua;
    }

    public async Task<List<MuiTiemDeXuatResponse>> MuiTiepTheoDichVuAsync(
        string maHoSo, DateOnly? taiNgay = null, CancellationToken ct = default)
    {
        var ngay = taiNgay ?? GioVietNam.Today;
        var ngaySinh = await NgaySinhAsync(maHoSo, ct);
        var daTiem = await LichSuAsync(maHoSo, ct);

        var vaccineDaTiem = daTiem.Select(d => d.MaVaccine).Distinct().ToList();
        var vaccine = await db.Vaccine
            .Where(v => vaccineDaTiem.Contains(v.MaVaccine) && v.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.DichVu)
            .Select(v => new { v.MaVaccine, v.TenVaccine, PhacDo = v.DsPhacDoTiem.OrderBy(p => p.MuiThu).ToList() })
            .ToListAsync(ct);

        var ketQua = new List<MuiTiemDeXuatResponse>();
        foreach (var v in vaccine)
        {
            var cacMui = daTiem.Where(d => d.MaVaccine == v.MaVaccine).OrderBy(d => d.Ngay).ToList();
            var tiepTheo = v.PhacDo.FirstOrDefault(p => p.MuiThu == cacMui.Count + 1);
            if (tiepTheo is null) continue; // đã hết phác đồ

            var duKien = cacMui[^1].Ngay.AddDays(tiepTheo.KhoangCachNgay);
            if (tiepTheo.DoTuoiToiThieu is { } tuoi) duKien = Max(duKien, ngaySinh.AddMonths(tuoi));
            var trangThai = duKien > ngay ? TrangThaiMuiDeXuat.ChuaDenHan
                : duKien.AddDays(SoNgayCoiLaQuaHan) < ngay ? TrangThaiMuiDeXuat.QuaHan
                : TrangThaiMuiDeXuat.DenHan;
            ketQua.Add(new(v.MaVaccine, v.TenVaccine, false, tiepTheo.MuiThu, tiepTheo.DoTuoiToiThieu, duKien, trangThai, tiepTheo.GhiChu));
        }
        return ketQua.OrderBy(x => x.NgayDuKien).ToList();
    }

    public async Task<KiemTraTiemResponse> KiemTraAsync(string maHoSo, string maVaccine, DateOnly ngayTiem, CancellationToken ct = default)
    {
        var ngaySinh = await NgaySinhAsync(maHoSo, ct);
        var v = await db.Vaccine.Where(x => x.MaVaccine == maVaccine)
                    .Select(x => new { x.TenVaccine, x.DoTuoiTu, x.DoTuoiDen, x.TrangThai, PhacDo = x.DsPhacDoTiem.OrderBy(p => p.MuiThu).ToList() })
                    .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Không tìm thấy vaccine.");
        var cacMui = await db.LichSuTiem.Where(l => l.MaHoSo == maHoSo && l.MaVaccine == maVaccine)
            .OrderBy(l => l.NgayTiem).Select(l => l.NgayTiem).ToListAsync(ct);

        var lyDo = new List<string>();
        var muiThu = cacMui.Count + 1;
        DateOnly? somNhat = null;
        var tuoi = GioVietNam.TuoiThang(ngaySinh, ngayTiem);

        if (!v.TrangThai) lyDo.Add($"{v.TenVaccine} hiện ngừng cung cấp.");
        if (v.DoTuoiTu is { } tu && tuoi < tu)
        {
            lyDo.Add($"Chưa đủ tuổi tiêm {v.TenVaccine} (từ {MoTaTuoi(tu)}).");
            somNhat = ngaySinh.AddMonths(tu);
        }
        // Độ tuổi tối đa chỉ áp dụng khi bắt đầu phác đồ; đang tiêm dở thì cho tiêm tiếp
        if (v.DoTuoiDen is { } den && tuoi > den && cacMui.Count == 0)
            lyDo.Add($"Đã quá độ tuổi bắt đầu tiêm {v.TenVaccine} (đến {MoTaTuoi(den)}).");

        if (v.PhacDo.Count > 0)
        {
            var mui = v.PhacDo.FirstOrDefault(p => p.MuiThu == muiThu);
            if (mui is null)
            {
                lyDo.Add($"Đã tiêm đủ {v.PhacDo.Count} mũi theo phác đồ của {v.TenVaccine}.");
            }
            else if (cacMui.Count > 0)
            {
                var sau = DateOnly.FromDateTime(cacMui[^1]).AddDays(mui.KhoangCachNgay);
                if (ngayTiem < sau)
                {
                    lyDo.Add($"Mũi {muiThu} phải cách mũi trước ít nhất {mui.KhoangCachNgay} ngày (sớm nhất {sau:dd/MM/yyyy}).");
                    somNhat = Max(somNhat ?? sau, sau);
                }
            }
        }
        return new KiemTraTiemResponse(lyDo.Count == 0, muiThu, somNhat, lyDo);
    }

    public async Task<DateOnly?> TinhNgayHenMuiTiepAsync(
        string maVaccine, int muiVuaTiem, DateOnly ngayTiem, DateOnly ngaySinh, CancellationToken ct = default)
    {
        var tiepTheo = await db.PhacDoTiem.FirstOrDefaultAsync(p => p.MaVaccine == maVaccine && p.MuiThu == muiVuaTiem + 1, ct);
        if (tiepTheo is null) return null;
        var ngay = ngayTiem.AddDays(tiepTheo.KhoangCachNgay);
        return tiepTheo.DoTuoiToiThieu is { } tuoi ? Max(ngay, ngaySinh.AddMonths(tuoi)) : ngay;
    }

    // ---------------- Hỗ trợ ----------------

    /// <summary>
    /// Mũi vaccine DỊCH VỤ thay được cho một loạt mũi TCMR khi phòng đủ các bệnh của loạt đó và được tiêm từ độ tuổi
    /// bắt đầu loạt (lùi 1 tháng) – ví dụ Hexaxim thay 5 trong 1, nhưng mũi Hexaxim lúc 2 tháng không thay được
    /// mũi DPT nhắc lúc 18 tháng. Mũi sơ sinh (0 tháng) không có thay thế; vaccine TCMR chỉ tính cho chính loạt của nó
    /// (5 trong 1 không thay viêm gan B sơ sinh, bOPV không thay IPV).
    /// </summary>
    private static bool ThayTheDuoc(MuiDaTiem mui, HashSet<string> benhCuaLoat, int tuoiBatDauLoat, DateOnly ngaySinh) =>
        !mui.LaTcmr && tuoiBatDauLoat > 0 && benhCuaLoat.Count > 0 && benhCuaLoat.IsSubsetOf(mui.Benh)
        && mui.Ngay >= ngaySinh.AddMonths(tuoiBatDauLoat - 1);

    private async Task<DateOnly> NgaySinhAsync(string maHoSo, CancellationToken ct) =>
        await db.HoSoBenhNhan.Where(h => h.MaHoSo == maHoSo).Select(h => (DateOnly?)h.NgaySinh).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Không tìm thấy hồ sơ người tiêm.");

    private async Task<List<MuiDaTiem>> LichSuAsync(string maHoSo, CancellationToken ct)
    {
        var rows = await db.LichSuTiem.Where(l => l.MaHoSo == maHoSo)
            .Select(l => new
            {
                l.MaVaccine, l.NgayTiem, LaTcmr = l.Vaccine.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr,
                Benh = l.Vaccine.DsVaccineNhomBenh.Select(b => b.MaNhomBenh).ToList(),
            })
            .ToListAsync(ct);
        return rows.Select(r => new MuiDaTiem(r.MaVaccine, DateOnly.FromDateTime(r.NgayTiem), r.Benh.ToHashSet(), r.LaTcmr)).ToList();
    }

    private async Task<Dictionary<string, HashSet<string>>> BenhTheoVaccineAsync(CancellationToken ct) =>
        (await db.VaccineNhomBenh.Select(x => new { x.MaVaccine, x.MaNhomBenh }).ToListAsync(ct))
        .GroupBy(x => x.MaVaccine).ToDictionary(g => g.Key, g => g.Select(x => x.MaNhomBenh).ToHashSet());

    private async Task<Dictionary<(string, int), int>> KhoangCachTheoMuiAsync(IEnumerable<string> maVaccine, CancellationToken ct)
    {
        var ids = maVaccine.Distinct().ToList();
        return (await db.PhacDoTiem.Where(p => ids.Contains(p.MaVaccine)).ToListAsync(ct))
            .ToDictionary(p => (p.MaVaccine, p.MuiThu), p => p.KhoangCachNgay);
    }

    private static DateOnly Max(DateOnly a, DateOnly b) => a > b ? a : b;

    private static string MoTaTuoi(int thang) => thang < 24 ? $"{thang} tháng tuổi" : $"{thang / 12} tuổi";
}
