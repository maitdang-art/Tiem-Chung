using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.TaiCoSo;

public class KhamSangLocService(
    IAppDbContext db, ICurrentUser currentUser, ILichTiemRuleEngine ruleEngine, IHoSoService hoSoService,
    IThongBaoService thongBaoService) : IKhamSangLocService
{
    public Task<List<PhieuTaiCoSoResponse>> HangChoAsync(string? tuKhoa, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        return db.PhieuDangKy.Where(p => p.MaCoSo == coSo && p.TrangThai == TrangThaiPhieu.ChoKham)
            .LocTuKhoa(tuKhoa)
            .OrderBy(p => p.NgayCapNhat) // thời điểm check-in
            .Select(PhieuTaiCoSo.ToResponse(db))
            .ToListAsync(ct);
    }

    public async Task<PhieuKhamResponse> LayAsync(string maPhieu, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        var phieu = await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu && p.MaCoSo == coSo)
                        .Select(PhieuTaiCoSo.ToResponse(db)).FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký tại cơ sở của bạn.");

        var choChiDinh = phieu.ChiTiet.Where(c => c.TrangThai == TrangThaiChiTiet.ChoTiem).ToList();
        var maVaccine = choChiDinh.Select(c => c.MaVaccine).Distinct().ToList();
        var chongChiDinh = await db.Vaccine.Where(v => maVaccine.Contains(v.MaVaccine))
            .ToDictionaryAsync(v => v.MaVaccine, v => v.ChongChiDinh, ct);

        var kiemTra = new List<KiemTraMuiResponse>();
        foreach (var c in choChiDinh)
            kiemTra.Add(new KiemTraMuiResponse(c.MaChiTiet, chongChiDinh.GetValueOrDefault(c.MaVaccine),
                await ruleEngine.KiemTraAsync(phieu.MaHoSo, c.MaVaccine, GioVietNam.Today, ct)));

        return new PhieuKhamResponse(
            phieu, await hoSoService.LayAsync(phieu.MaHoSo, ct), await hoSoService.SoTiemAsync(phieu.MaHoSo, ct), kiemTra);
    }

    public async Task<string> KhamAsync(string maPhieu, KhamSangLocRequest request, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy
            .Include(p => p.HoSo).Include(p => p.DsThanhToan)
            .Include(p => p.DsChiTietPhieuDangKy).ThenInclude(c => c.Vaccine)
            .TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (phieu.TrangThai != TrangThaiPhieu.ChoKham) throw new ConflictException("Phiếu chưa check-in hoặc đã được khám.");

        var choChiDinh = phieu.DsChiTietPhieuDangKy.Where(c => c.TrangThai == TrangThaiChiTiet.ChoTiem).ToList();
        var quyetDinh = DocQuyetDinh(request, choChiDinh);
        await KiemTraQuyetDinhAsync(phieu, request, choChiDinh, quyetDinh, ct);

        var kham = new KhamSangLoc
        {
            MaPhieu = phieu.MaPhieu, MaBacSi = currentUser.Id, CanNang = request.CanNang, NhietDo = request.NhietDo,
            HuyetAp = request.HuyetAp?.Trim(), NhipTim = request.NhipTim, KetQuaKham = GhiChuKham(request),
            KetLuan = request.KetLuan, CamKetTiem = request.CamKetTiem, ThoiGianKham = DateTime.UtcNow,
        };
        db.KhamSangLoc.Add(kham);
        foreach (var c in choChiDinh) c.TrangThai = quyetDinh[c.MaChiTiet];

        var coMuiDuocTiem = quyetDinh.Values.Contains(TrangThaiChiTiet.DuocChiDinh);
        phieu.TrangThai = coMuiDuocTiem ? TrangThaiPhieu.ChoTiem : TrangThaiPhieu.TamHoan;
        phieu.NgayCapNhat = DateTime.UtcNow;
        var soTienHoan = coMuiDuocTiem ? 0 : PhieuTaiCoSo.HoanTienPhanChuaTiem(phieu);
        await db.SaveChangesAsync(ct);

        if (!coMuiDuocTiem)
            await thongBaoService.TaoAsync(new TaoThongBaoRequest(
                phieu.MaTaiKhoan, "Tạm hoãn tiêm sau khám sàng lọc",
                $"Sau khám sàng lọc, bác sĩ chưa chỉ định tiêm cho {phieu.HoSo.HoTen} (phiếu {phieu.SoDon}). "
                + "Bạn có thể đặt lịch lại khi sức khỏe ổn định theo tư vấn của bác sĩ."
                + PhieuTaiCoSo.CauHoanTien(soTienHoan),
                LoaiThongBao.HeThong, phieu.MaPhieu), ct);
        return kham.MaKham;
    }

    // ---------------- Hỗ trợ ----------------

    /// <summary>Mỗi mũi đang chờ phải có đúng một quyết định, không thừa không thiếu.</summary>
    private static Dictionary<string, string> DocQuyetDinh(KhamSangLocRequest request, List<ChiTietPhieuDangKy> choChiDinh)
    {
        if (choChiDinh.Count == 0) throw new ConflictException("Phiếu không còn mũi nào chờ chỉ định.");
        var quyetDinh = request.ChiDinh.DistinctBy(x => x.MaChiTiet).ToDictionary(x => x.MaChiTiet, x => x.TrangThai);
        var maCanQuyetDinh = choChiDinh.Select(c => c.MaChiTiet).ToHashSet();
        if (quyetDinh.Count != request.ChiDinh.Count || !maCanQuyetDinh.SetEquals(quyetDinh.Keys))
            throw new BadRequestException("Cần chọn chỉ định cho từng mũi của phiếu.");
        if (quyetDinh.Values.Any(v => !QuyTrinhTaiCoSo.QuyetDinhKham.Contains(v)))
            throw new BadRequestException("Chỉ định không hợp lệ.");
        return quyetDinh;
    }

    private async Task KiemTraQuyetDinhAsync(
        PhieuDangKy phieu, KhamSangLocRequest request, List<ChiTietPhieuDangKy> choChiDinh, Dictionary<string, string> quyetDinh,
        CancellationToken ct)
    {
        var duocTiem = choChiDinh.Where(c => quyetDinh[c.MaChiTiet] == TrangThaiChiTiet.DuocChiDinh).ToList();
        if (request.KetLuan == KetLuanKham.DuDieuKien)
        {
            if (!request.CamKetTiem)
                throw new BadRequestException("Người được tiêm hoặc người giám hộ cần đồng ý cam kết tiêm.",
                    new Dictionary<string, string[]> { ["camKetTiem"] = ["Cần cam kết tiêm khi kết luận đủ điều kiện."] });
            if (duocTiem.Count == 0) throw new BadRequestException("Kết luận đủ điều kiện tiêm cần chỉ định tiêm ít nhất một mũi.");
        }
        else if (duocTiem.Count > 0)
        {
            throw new BadRequestException("Chỉ được chỉ định tiêm khi kết luận đủ điều kiện tiêm.");
        }

        if (duocTiem.Count > 0 && request.NhietDo >= QuyTrinhTaiCoSo.NhietDoSot
            && !(request.BoQuaCanhBaoSot && !string.IsNullOrWhiteSpace(request.LyDoBoQuaCanhBaoSot)))
            throw new BadRequestException(
                $"Thân nhiệt {request.NhietDo:0.0} °C (từ {QuyTrinhTaiCoSo.NhietDoSot:0.0} °C) – cần tạm hoãn tiêm, "
                + "hoặc ghi rõ lý do nếu vẫn chỉ định tiêm.",
                new Dictionary<string, string[]> { ["lyDoBoQuaCanhBaoSot"] = ["Ghi lý do vẫn chỉ định tiêm khi sốt."] });

        // Rule Engine: độ tuổi, khoảng cách mũi, số mũi tối đa
        foreach (var c in duocTiem)
        {
            var kq = await ruleEngine.KiemTraAsync(phieu.MaHoSo, c.MaVaccine, GioVietNam.Today, ct);
            if (!kq.DuocTiem) throw new BadRequestException($"Không thể chỉ định {c.Vaccine.TenVaccine}: {string.Join(" ", kq.LyDo)}");
        }
    }

    /// <summary>Kết quả khám; lý do vẫn tiêm khi sốt được ghi kèm (ERD chưa có cột riêng).</summary>
    private static string? GhiChuKham(KhamSangLocRequest r)
    {
        var ketQua = r.KetQuaKham?.Trim();
        if (r.NhietDo < QuyTrinhTaiCoSo.NhietDoSot || !r.BoQuaCanhBaoSot || string.IsNullOrWhiteSpace(r.LyDoBoQuaCanhBaoSot))
            return string.IsNullOrEmpty(ketQua) ? null : ketQua;
        var ghiChu = $"Vẫn chỉ định tiêm dù thân nhiệt {r.NhietDo:0.0} °C. Lý do: {r.LyDoBoQuaCanhBaoSot.Trim()}";
        return string.IsNullOrEmpty(ketQua) ? ghiChu : $"{ketQua}\n{ghiChu}";
    }
}
