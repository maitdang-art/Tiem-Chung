using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services.DatLich;

public class PhieuCuaToiService(
    IAppDbContext db, ICurrentUser currentUser, ILichTiemRuleEngine ruleEngine, IThongBaoService thongBaoService)
    : IPhieuCuaToiService
{
    public Task<BasePaginationResponse<PhieuTomTatResponse>> LayDanhSachAsync(PhieuCuaToiQuery query, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var q = db.PhieuDangKy.Where(p => p.MaTaiKhoan == ma);
        if (!string.IsNullOrEmpty(query.TrangThai)) q = q.Where(p => p.TrangThai == query.TrangThai);
        if (query.MaHoSo is { } maHoSo) q = q.Where(p => p.MaHoSo == maHoSo);
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim();
            q = q.Where(p => p.SoDon.Contains(tuKhoa) || p.HoSo.HoTen.Contains(tuKhoa));
        }

        // Phiếu dịch vụ hẹn theo khung giờ, phiếu TCMR hẹn theo đợt tiêm
        return q.OrderByDescending(p => p.NgayTao)
            .Select(p => new PhieuTomTatResponse(
                p.MaPhieu, p.SoDon, p.MaHoSo, p.HoSo.HoTen, p.CoSo.TenCoSo,
                new LichHenResponse(
                    p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau,
                    p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayKetThuc,
                    p.KhungGio != null ? p.KhungGio.GioBatDau : p.Dot!.GioBatDau,
                    p.KhungGio != null ? p.KhungGio.GioKetThuc : p.Dot!.GioKetThuc,
                    p.MaKhungGio, p.MaDot, p.Dot != null ? p.Dot.TenDot : null),
                p.DsChiTietPhieuDangKy.OrderBy(c => c.Vaccine.TenVaccine).Select(c => c.Vaccine.TenVaccine).ToList(),
                p.TongTien, p.TrangThai, p.TrangThaiThanhToan, p.NgayTao))
            .ToPageAsync(query, ct);
    }

    public async Task<PhieuChiTietResponse> LayChiTietAsync(string maPhieu, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var phieu = await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu && p.MaTaiKhoan == ma)
                        .Select(p => new PhieuChiTietResponse(
                            p.MaPhieu, p.SoDon,
                            new NguoiTiemResponse(p.MaHoSo, p.HoSo.HoTen, p.HoSo.NgaySinh, p.HoSo.GioiTinh),
                            new CoSoTomTatResponse(p.MaCoSo, p.CoSo.TenCoSo, p.CoSo.DiaChi, p.CoSo.SoDienThoai),
                            new LichHenResponse(
                                p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau,
                                p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayKetThuc,
                                p.KhungGio != null ? p.KhungGio.GioBatDau : p.Dot!.GioBatDau,
                                p.KhungGio != null ? p.KhungGio.GioKetThuc : p.Dot!.GioKetThuc,
                                p.MaKhungGio, p.MaDot, p.Dot != null ? p.Dot.TenDot : null),
                            p.TongTien, p.TrangThai, p.TrangThaiThanhToan, p.LyDo, p.NgayTao, p.NgayCapNhat,
                            p.DsChiTietPhieuDangKy.OrderBy(c => c.Vaccine.TenVaccine)
                                .Select(c => new ChiTietPhieuResponse(
                                    c.MaChiTiet, c.MaVaccine, c.Vaccine.TenVaccine, c.MuiThu, c.DonGia, c.TrangThai))
                                .ToList(),
                            p.DsThanhToan.OrderByDescending(t => t.NgayThanhToan)
                                .Select(t => new ThanhToanResponse(
                                    t.MaThanhToan, t.PhuongThuc, t.SoTien, t.MaGiaoDich, t.TrangThai, t.SoTienHoan, t.NgayThanhToan))
                                .ToList(),
                            p.DsKhamSangLoc.OrderByDescending(k => k.ThoiGianKham)
                                .Select(k => new KhamSangLocTomTatResponse(
                                    k.ThoiGianKham, k.BacSi.HoTen, k.NhietDo, k.CanNang, k.HuyetAp, k.NhipTim, k.KetQuaKham, k.KetLuan))
                                .FirstOrDefault()))
                        .FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký.");

        return phieu with
        {
            DuocHuy = DieuKienDatLich.DuocHuy(phieu.TrangThai, phieu.LichHen.TuNgay),
            DuocDoiLich = phieu.LichHen.MaKhungGio != null && DieuKienDatLich.DuocHuy(phieu.TrangThai, phieu.LichHen.TuNgay),
            DuocThanhToan = DieuKienDatLich.DuocThanhToanOnline(
                phieu.LichHen.MaKhungGio != null, phieu.TrangThai, phieu.TrangThaiThanhToan, phieu.TongTien),
        };
    }

    public async Task HuyAsync(string maPhieu, HuyPhieuRequest request, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var phieu = await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu && p.MaTaiKhoan == ma)
                        .Select(p => new { p.TrangThai, p.MaKhungGio, NgayHen = p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau })
                        .FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký.");
        if (!QuyDinhDatLich.PhieuDuocHuy.Contains(phieu.TrangThai))
            throw new ConflictException("Phiếu đã được tiếp nhận hoặc đã kết thúc nên không thể hủy.");
        if (!DieuKienDatLich.DuocHuy(phieu.TrangThai, phieu.NgayHen))
            throw new ConflictException("Lịch hẹn đã qua nên không thể hủy.");

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // UPDATE có điều kiện: hai yêu cầu hủy cùng lúc thì chỉ một yêu cầu được trả chỗ khung giờ
        var daHuy = await db.PhieuDangKy
            .Where(p => p.MaPhieu == maPhieu && QuyDinhDatLich.PhieuDuocHuy.Contains(p.TrangThai))
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.TrangThai, TrangThaiPhieu.DaHuy)
                .SetProperty(p => p.LyDo, request.LyDo.Trim())
                .SetProperty(p => p.NgayCapNhat, DateTime.UtcNow)
                .SetProperty(p => p.TrangThaiThanhToan, p => p.TrangThaiThanhToan == TrangThaiThanhToanPhieu.DaThanhToan
                    ? TrangThaiThanhToanPhieu.HoanTien
                    : p.TrangThaiThanhToan), ct);
        if (daHuy == 0) throw new ConflictException("Phiếu vừa được cập nhật, vui lòng tải lại trang.");

        await db.ChiTietPhieuDangKy.Where(c => c.MaPhieu == maPhieu && QuyDinhDatLich.ChiTietDangCho.Contains(c.TrangThai))
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.TrangThai, TrangThaiChiTiet.DaHuy), ct);
        if (phieu.MaKhungGio is { } maKhungGio)
            await db.KhungGio.Where(k => k.MaKhungGio == maKhungGio && k.SoLuongDaDat > 0)
                .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat - 1), ct);
        // Chỉ ghi nhận hoàn tiền; việc chuyển trả tiền thật do bộ phận thu ngân thực hiện ngoài hệ thống
        await db.ThanhToan.Where(t => t.MaPhieu == maPhieu && t.TrangThai == TrangThaiThanhToan.ThanhCong)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.TrangThai, TrangThaiThanhToan.DaHoanTien)
                .SetProperty(t => t.SoTienHoan, t => (decimal?)t.SoTien), ct);
        await tx.CommitAsync(ct);
    }

    public async Task DoiLichHenAsync(string maPhieu, DoiLichHenRequest request, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var phieu = await db.PhieuDangKy.Include(p => p.DsChiTietPhieuDangKy)
                        .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu && p.MaTaiKhoan == ma, ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký.");
        if (phieu.MaKhungGio is not { } maKhungGioCu || !QuyDinhDatLich.PhieuDuocDoiLich.Contains(phieu.TrangThai))
            throw new ConflictException("Chỉ đổi lịch được phiếu tiêm dịch vụ chưa đến cơ sở.");
        if (await db.KhungGio.AnyAsync(k => k.MaKhungGio == maKhungGioCu && k.Ngay < GioVietNam.Today, ct))
            throw new ConflictException("Lịch hẹn đã qua nên không thể đổi. Vui lòng đặt lịch mới.");
        if (maKhungGioCu == request.MaKhungGio) throw new BadRequestException("Vui lòng chọn khung giờ khác khung giờ hiện tại.");

        var khungGio = await db.KhungGio.Where(k => k.MaKhungGio == request.MaKhungGio)
                           .Select(k => new { k.MaCoSo, k.Ngay, k.GioKetThuc, CoSoHoatDong = k.CoSo.TrangThai })
                           .FirstOrDefaultAsync(ct)
                       ?? throw new NotFoundException("Không tìm thấy khung giờ.");
        if (!DieuKienDatLich.KhungGioConDatDuoc(khungGio.Ngay, khungGio.GioKetThuc) || !khungGio.CoSoHoatDong)
            throw new BadRequestException("Khung giờ đã qua hoặc cơ sở tạm ngừng hoạt động, vui lòng chọn khung giờ khác.");

        // Điều kiện tiêm phụ thuộc ngày hẹn nên kiểm tra lại theo ngày mới
        var lyDo = new List<string>();
        foreach (var c in phieu.DsChiTietPhieuDangKy.Where(c => c.TrangThai != TrangThaiChiTiet.DaHuy))
        {
            var kiemTra = await ruleEngine.KiemTraAsync(phieu.MaHoSo, c.MaVaccine, khungGio.Ngay, ct);
            if (!kiemTra.DuocTiem) lyDo.AddRange(kiemTra.LyDo);
        }
        if (lyDo.Count > 0) throw new BadRequestException(string.Join(" ", lyDo));

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var giuCho = await db.KhungGio
            .Where(k => k.MaKhungGio == request.MaKhungGio && k.SoLuongDaDat < k.SoLuongToiDa)
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat + 1), ct);
        if (giuCho == 0) throw new ConflictException("Khung giờ vừa hết chỗ, vui lòng chọn khung giờ khác.");
        await db.KhungGio.Where(k => k.MaKhungGio == maKhungGioCu && k.SoLuongDaDat > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat - 1), ct);

        phieu.MaKhungGio = request.MaKhungGio;
        phieu.MaCoSo = khungGio.MaCoSo;
        phieu.LyDo = null;
        phieu.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await thongBaoService.GuiChoLeTanCoSoAsync(phieu.MaCoSo, "Người dân đã đổi lịch hẹn",
            $"Phiếu {phieu.SoDon} đổi sang ngày {khungGio.Ngay:dd/MM/yyyy}.", LoaiThongBao.PhieuMoi, phieu.MaPhieu, ct);
    }
}
