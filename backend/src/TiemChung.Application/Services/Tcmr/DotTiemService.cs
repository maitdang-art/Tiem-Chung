using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.Tcmr;

public class DotTiemService(
    IAppDbContext db, ICurrentUser currentUser, IThongBaoService thongBaoService, IPhieuQuaHanService phieuQuaHan) : IDotTiemService
{
    public Task<BasePaginationResponse<DotTiemResponse>> LayDanhSachAsync(DotTiemQuery query, CancellationToken ct = default)
    {
        var q = db.DotTiemChung.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.TrangThai)) q = q.Where(d => d.TrangThai == query.TrangThai);
        if (query.MaCoSo is { } maCoSo) q = q.Where(d => d.MaCoSo == maCoSo);
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(d => d.TenDot.ToLower().Contains(tuKhoa) || d.CoSo.TenCoSo.ToLower().Contains(tuKhoa));
        }
        return q.OrderByDescending(d => d.NgayBatDau).ThenBy(d => d.TenDot).Select(DotTiemQuyTac.ToResponse).ToPageAsync(query, ct);
    }

    public async Task<DotTiemResponse> LayAsync(string maDot, CancellationToken ct = default) =>
        await db.DotTiemChung.Where(d => d.MaDot == maDot).Select(DotTiemQuyTac.ToResponse).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");

    public Task<List<CoSoLuaChonResponse>> LayCoSoAsync(CancellationToken ct = default) =>
        db.CoSoYTe.Where(c => c.TrangThai).OrderBy(c => c.TenCoSo)
            .Select(c => new CoSoLuaChonResponse(c.MaCoSo, c.TenCoSo, c.DiaChi, c.MaPhuongXa, c.PhuongXa.TenPhuongXa))
            .ToListAsync(ct);

    public async Task<string> TaoAsync(LuuDotTiemRequest request, CancellationToken ct = default)
    {
        await KiemTraDuLieuAsync(request, ct);
        KiemTraNgayBatDau(request.NgayBatDau);
        var maChuongTrinh = await db.ChuongTrinhTiemChung.Where(c => c.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr)
                                .Select(c => (string?)c.MaChuongTrinh).FirstOrDefaultAsync(ct)
                            ?? throw new NotFoundException("Chưa có chương trình tiêm chủng mở rộng.");

        var dot = new DotTiemChung { MaChuongTrinh = maChuongTrinh, MaNguoiTao = currentUser.Id, TrangThai = TrangThaiDot.SapDienRa };
        GanDuLieu(dot, request);
        foreach (var v in request.Vaccine)
            dot.DsDotTiemVaccine.Add(new DotTiemVaccine { MaVaccine = v.MaVaccine, SoLuongCap = v.SoLuongCap });
        foreach (var maPhuongXa in await PhamViAsync(request, ct))
            dot.DsDotTiemPhuongXa.Add(new DotTiemPhuongXa { MaPhuongXa = maPhuongXa });
        db.DotTiemChung.Add(dot);
        await db.SaveChangesAsync(ct);
        return dot.MaDot;
    }

    public async Task CapNhatAsync(string maDot, LuuDotTiemRequest request, CancellationToken ct = default)
    {
        var dot = await db.DotTiemChung.Include(d => d.DsDotTiemVaccine).Include(d => d.DsDotTiemPhuongXa)
                      .FirstOrDefaultAsync(d => d.MaDot == maDot, ct)
                  ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");
        if (dot.TrangThai is TrangThaiDot.DaKetThuc or TrangThaiDot.DaHuy)
            throw new ConflictException("Đợt tiêm đã kết thúc hoặc đã hủy nên không thể sửa.");
        if (request.MaCoSo != dot.MaCoSo
            || request.NgayBatDau.Year != dot.NgayBatDau.Year || request.NgayBatDau.Month != dot.NgayBatDau.Month)
            throw new BadRequestException(
                "Không thể đổi cơ sở hoặc tháng bắt đầu của đợt vì chúng là một phần mã đợt. Hãy hủy đợt và tạo đợt mới.");
        await KiemTraDuLieuAsync(request, ct);
        if (request.NgayBatDau != dot.NgayBatDau) KiemTraNgayBatDau(request.NgayBatDau);
        await KiemTraThayDoiKhiDaCoDangKyAsync(dot, request, ct);

        GanDuLieu(dot, request);
        var giuLai = request.Vaccine.ToDictionary(v => v.MaVaccine, v => v.SoLuongCap);
        foreach (var cu in dot.DsDotTiemVaccine.Where(v => !giuLai.ContainsKey(v.MaVaccine)).ToList())
            db.DotTiemVaccine.Remove(cu);
        foreach (var (maVaccine, soLuongCap) in giuLai)
        {
            var cu = dot.DsDotTiemVaccine.FirstOrDefault(v => v.MaVaccine == maVaccine);
            if (cu is null) dot.DsDotTiemVaccine.Add(new DotTiemVaccine { MaVaccine = maVaccine, SoLuongCap = soLuongCap });
            else cu.SoLuongCap = soLuongCap;
        }
        // Phạm vi mới chỉ ảnh hưởng lời mời gửi sau; lời mời đã gửi giữ nguyên
        var phamVi = await PhamViAsync(request, ct);
        foreach (var cu in dot.DsDotTiemPhuongXa.Where(p => !phamVi.Contains(p.MaPhuongXa)).ToList())
            db.DotTiemPhuongXa.Remove(cu);
        foreach (var maPhuongXa in phamVi.Where(m => dot.DsDotTiemPhuongXa.All(p => p.MaPhuongXa != m)))
            dot.DsDotTiemPhuongXa.Add(new DotTiemPhuongXa { MaPhuongXa = maPhuongXa });
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maDot, CancellationToken ct = default)
    {
        var dot = await db.DotTiemChung.Include(d => d.DsDotTiemVaccine).Include(d => d.DsDotTiemPhuongXa)
                      .FirstOrDefaultAsync(d => d.MaDot == maDot, ct)
                  ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");
        if (await db.PhieuDangKy.AnyAsync(p => p.MaDot == maDot, ct) || await db.ThongBao.AnyAsync(t => t.MaDot == maDot, ct)
            || await db.MoiTiem.AnyAsync(m => m.MaDot == maDot, ct))
            throw new ConflictException("Đợt đã có người đăng ký hoặc đã gửi lời mời nên không thể xóa. Hãy hủy đợt.");

        db.DotTiemVaccine.RemoveRange(dot.DsDotTiemVaccine);
        db.DotTiemPhuongXa.RemoveRange(dot.DsDotTiemPhuongXa);
        db.DotTiemChung.Remove(dot);
        await db.SaveChangesAsync(ct);
    }

    public async Task DoiTrangThaiAsync(string maDot, DoiTrangThaiDotRequest request, CancellationToken ct = default)
    {
        var dot = await db.DotTiemChung.Include(d => d.CoSo).FirstOrDefaultAsync(d => d.MaDot == maDot, ct)
                  ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");
        var (cu, moi) = (dot.TrangThai, request.TrangThai);
        var lyDo = request.LyDo?.Trim();
        KiemTraChuyenTrangThai(dot, moi, lyDo);

        var phieu = await db.PhieuDangKy.Include(p => p.HoSo).Include(p => p.DsChiTietPhieuDangKy)
            .Where(p => p.MaDot == maDot && TcmrConstants.TrangThaiPhieuChuaXong.Contains(p.TrangThai))
            .ToListAsync(ct);
        dot.TrangThai = moi;
        if (moi == TrangThaiDot.DaHuy) HuyPhieu(phieu, $"Đợt tiêm bị hủy: {lyDo}");
        await db.SaveChangesAsync(ct);
        // Kết thúc đợt: lịch hẹn chưa đến chuyển QUA_HAN (không còn chặn đăng ký vaccine cùng bệnh ở nơi khác)
        if (moi == TrangThaiDot.DaKetThuc) await phieuQuaHan.DongPhieuQuaHanAsync(maDot, ct);

        if (NoiDungThongBao(dot, cu, moi, lyDo) is not { } thongBao || phieu.Count == 0) return;
        await thongBaoService.TaoNhieuAsync(phieu.Select(p => new TaoThongBaoRequest(
            p.MaTaiKhoan, thongBao.TieuDe, $"Phiếu {p.SoDon} của {p.HoSo.HoTen}: {thongBao.NoiDung}",
            LoaiThongBao.HeThong, p.MaPhieu, dot.MaDot)), ct);
    }

    public async Task<BasePaginationResponse<DangKyDotResponse>> LayDangKyAsync(
        string maDot, DangKyDotQuery query, CancellationToken ct = default)
    {
        if (!await db.DotTiemChung.AnyAsync(d => d.MaDot == maDot, ct)) throw new NotFoundException("Không tìm thấy đợt tiêm.");

        var q = db.PhieuDangKy.Where(p => p.MaDot == maDot);
        if (!string.IsNullOrWhiteSpace(query.TrangThai)) q = q.Where(p => p.TrangThai == query.TrangThai);
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(p => p.HoSo.HoTen.ToLower().Contains(tuKhoa) || p.SoDon.ToLower().Contains(tuKhoa)
                             || (p.TaiKhoan != null && p.TaiKhoan.SoDienThoai.Contains(tuKhoa))
                             || (p.HoSo.SdtNguoiLienHe != null && p.HoSo.SdtNguoiLienHe.Contains(tuKhoa)));
        }
        return await q.OrderBy(p => p.NgayTao)
            .Select(p => new DangKyDotResponse(
                p.MaPhieu, p.SoDon, p.MaHoSo, p.HoSo.HoTen, p.HoSo.NgaySinh, p.HoSo.GioiTinh, p.TaiKhoan != null ? p.TaiKhoan.HoTen : p.HoSo.HoTenNguoiLienHe ?? "",
                p.TaiKhoan != null ? p.TaiKhoan.SoDienThoai : p.HoSo.SdtNguoiLienHe ?? "", p.TrangThai, p.LyDo, p.NgayTao,
                p.DsChiTietPhieuDangKy.OrderBy(c => c.Vaccine.TenVaccine)
                    .Select(c => new MuiDangKyResponse(c.MaVaccine, c.Vaccine.TenVaccine, c.MuiThu, c.TrangThai)).ToList()))
            .ToPageAsync(query, ct);
    }

    // ---------------- Hỗ trợ ----------------

    private async Task KiemTraDuLieuAsync(LuuDotTiemRequest r, CancellationToken ct)
    {
        if (r.NgayKetThuc < r.NgayBatDau) throw LoiTruong("ngayKetThuc", "Ngày kết thúc phải từ ngày bắt đầu trở đi.");
        if (r.GioKetThuc <= r.GioBatDau) throw LoiTruong("gioKetThuc", "Giờ kết thúc phải sau giờ bắt đầu.");
        if (r.DoTuoiTuThang > r.DoTuoiDenThang) throw LoiTruong("doTuoiDenThang", "Độ tuổi đến phải lớn hơn hoặc bằng độ tuổi từ.");

        if (!await db.CoSoYTe.AnyAsync(c => c.MaCoSo == r.MaCoSo && c.TrangThai, ct))
            throw LoiTruong("maCoSo", "Cơ sở y tế không tồn tại hoặc đã ngừng hoạt động.");

        var maVaccine = r.Vaccine.Select(v => v.MaVaccine).ToList();
        if (maVaccine.Distinct().Count() != maVaccine.Count) throw new BadRequestException("Mỗi vắc xin chỉ được chọn một lần.");
        var soTcmr = await db.Vaccine.CountAsync(
            v => maVaccine.Contains(v.MaVaccine) && v.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr, ct);
        if (soTcmr != maVaccine.Count) throw new BadRequestException("Chỉ được chọn vắc xin thuộc chương trình tiêm chủng mở rộng.");
        await CanhBaoDoTuoiAsync(r, maVaccine, ct);
    }

    /// <summary>
    /// Đợt rộng hơn khoảng tuổi của từng vắc xin là bình thường (đợt cho trẻ dưới 6 tuổi có cả vắc xin sởi từ 9 tháng).
    /// Chỉ cảnh báo khi KHÔNG ai trong độ tuổi của đợt tiêm được vắc xin đó – thường là chọn nhầm; vẫn cho lưu khi đã xác nhận
    /// (ví dụ đợt tiêm sởi sớm cho trẻ 6–8 tháng khi có dịch).
    /// </summary>
    private async Task CanhBaoDoTuoiAsync(LuuDotTiemRequest r, List<string> maVaccine, CancellationToken ct)
    {
        if (r.BoQuaCanhBao) return;
        var dotTu = r.DoTuoiTuThang ?? 0;
        var dotDen = r.DoTuoiDenThang ?? int.MaxValue;
        var ds = await db.Vaccine.Where(v => maVaccine.Contains(v.MaVaccine))
            .Select(v => new { v.TenVaccine, v.DoTuoiTu, v.DoTuoiDen }).ToListAsync(ct);
        var canhBao = ds
            .Where(v => (v.DoTuoiTu ?? 0) > dotDen || (v.DoTuoiDen ?? int.MaxValue) < dotTu)
            .Select(v => $"{v.TenVaccine} được dùng {DoTuoiQuyTac.MoTa(v.DoTuoiTu, v.DoTuoiDen)} – "
                         + $"không ai trong độ tuổi của đợt ({DoTuoiQuyTac.MoTa(r.DoTuoiTuThang, r.DoTuoiDenThang)}) tiêm được.")
            .ToList();
        if (canhBao.Count > 0) throw new CanhBaoException(canhBao);
    }

    /// <summary>
    /// Phạm vi địa bàn mời tiêm: đợt của trạm y tế = đúng phường/xã của trạm (TCMR quản lý theo địa bàn);
    /// đợt của trung tâm = các phường/xã quản trị viên chọn, trống = toàn thành phố.
    /// </summary>
    private async Task<List<string>> PhamViAsync(LuuDotTiemRequest r, CancellationToken ct)
    {
        if (DotTiemQuyTac.LaTramYTe(r.MaCoSo))
            return [await db.CoSoYTe.Where(c => c.MaCoSo == r.MaCoSo).Select(c => c.MaPhuongXa).FirstAsync(ct)];
        var ds = (r.PhamVi ?? []).Where(m => !string.IsNullOrWhiteSpace(m)).Distinct().ToList();
        if (ds.Count > 0 && await db.PhuongXa.CountAsync(p => ds.Contains(p.MaPhuongXa), ct) != ds.Count)
            throw LoiTruong("phamVi", "Có phường/xã không hợp lệ trong phạm vi địa bàn.");
        return ds;
    }

    private static void KiemTraNgayBatDau(DateOnly ngayBatDau)
    {
        if (ngayBatDau < GioVietNam.Today) throw LoiTruong("ngayBatDau", "Ngày bắt đầu không được ở quá khứ.");
    }

    /// <summary>Đợt đã có người đăng ký thì giữ nguyên cơ sở, ngày; số lượng không được nhỏ hơn số đã đăng ký.</summary>
    private async Task KiemTraThayDoiKhiDaCoDangKyAsync(DotTiemChung dot, LuuDotTiemRequest r, CancellationToken ct)
    {
        var soDangKy = await db.PhieuDangKy.CountAsync(
            p => p.MaDot == dot.MaDot && TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai), ct);
        if (soDangKy == 0) return;

        if (r.MaCoSo != dot.MaCoSo || r.NgayBatDau != dot.NgayBatDau || r.NgayKetThuc != dot.NgayKetThuc)
            throw new ConflictException("Đợt đã có người đăng ký nên không thể đổi cơ sở hoặc ngày tiêm. Hãy hủy đợt và tạo đợt mới.");
        if (r.SoLuongToiDa < soDangKy)
            throw LoiTruong("soLuongToiDa", $"Đợt đã có {soDangKy} người đăng ký, số lượng tối đa không được nhỏ hơn.");

        foreach (var (maVaccine, soMui) in await db.DemLieuDaDangKyAsync(dot.MaDot, ct))
        {
            var moi = r.Vaccine.FirstOrDefault(v => v.MaVaccine == maVaccine)
                      ?? throw new ConflictException("Không thể bỏ vắc xin đã có người đăng ký khỏi đợt.");
            if (moi.SoLuongCap < soMui)
                throw new ConflictException($"Số liều cấp không được nhỏ hơn số mũi đã đăng ký ({soMui}).");
        }
    }

    private static void KiemTraChuyenTrangThai(DotTiemChung dot, string moi, string? lyDo)
    {
        if (!TcmrConstants.ChuyenTrangThaiDot[dot.TrangThai].Contains(moi))
            throw new ConflictException(
                $"Không thể chuyển đợt từ \"{TcmrConstants.TenTrangThaiDot[dot.TrangThai]}\" sang \"{TcmrConstants.TenTrangThaiDot[moi]}\".");
        if ((moi is TrangThaiDot.TamDung or TrangThaiDot.DaHuy) && string.IsNullOrEmpty(lyDo))
            throw LoiTruong("lyDo", "Nhập lý do tạm dừng hoặc hủy đợt.");
        if (moi == TrangThaiDot.DangDienRa && GioVietNam.Today < dot.NgayBatDau)
            throw new ConflictException("Chưa đến ngày bắt đầu đợt tiêm.");
        if (moi == TrangThaiDot.SapDienRa && GioVietNam.Today >= dot.NgayBatDau)
            throw new ConflictException("Đợt đã đến ngày tiêm, hãy chuyển sang \"Đang diễn ra\".");
    }

    private static void GanDuLieu(DotTiemChung d, LuuDotTiemRequest r)
    {
        d.TenDot = r.TenDot.Trim();
        d.MaCoSo = r.MaCoSo;
        d.NgayBatDau = r.NgayBatDau;
        d.NgayKetThuc = r.NgayKetThuc;
        d.GioBatDau = r.GioBatDau;
        d.GioKetThuc = r.GioKetThuc;
        d.DoTuoiTuThang = r.DoTuoiTuThang;
        d.DoTuoiDenThang = r.DoTuoiDenThang;
        d.SoLuongToiDa = r.SoLuongToiDa;
    }

    private static void HuyPhieu(List<PhieuDangKy> phieu, string lyDo)
    {
        foreach (var p in phieu)
        {
            p.TrangThai = TrangThaiPhieu.DaHuy;
            p.LyDo = lyDo;
            p.NgayCapNhat = DateTime.UtcNow;
            foreach (var c in p.DsChiTietPhieuDangKy.Where(c => c.TrangThai != TrangThaiChiTiet.DaTiem))
                c.TrangThai = TrangThaiChiTiet.DaHuy;
        }
    }

    /// <summary>Thông báo cho người đã đăng ký khi đợt bị hủy, tạm dừng hoặc tiếp tục; null nếu không cần báo.</summary>
    private static (string TieuDe, string NoiDung)? NoiDungThongBao(DotTiemChung dot, string cu, string moi, string? lyDo) => moi switch
    {
        TrangThaiDot.DaHuy => ("Đợt tiêm chủng mở rộng bị hủy",
            $"đợt \"{dot.TenDot}\" ({dot.MoTaLich()}) đã bị hủy. Lý do: {lyDo}. Phiếu đăng ký đã được hủy, "
            + "vui lòng theo dõi và đăng ký đợt tiếp theo."),
        TrangThaiDot.TamDung => ("Đợt tiêm chủng mở rộng tạm dừng",
            $"đợt \"{dot.TenDot}\" tạm dừng. Lý do: {lyDo}. Phiếu đăng ký vẫn được giữ, hệ thống sẽ thông báo khi đợt tiếp tục."),
        _ when cu == TrangThaiDot.TamDung => ("Đợt tiêm chủng mở rộng tiếp tục",
            $"đợt \"{dot.TenDot}\" đã tiếp tục: {dot.MoTaLich()}. Vui lòng mang theo sổ tiêm chủng."),
        _ => null,
    };

    private static BadRequestException LoiTruong(string truong, string message) => BadRequestException.Truong(truong, message);
}
