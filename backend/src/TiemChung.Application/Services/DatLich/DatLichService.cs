using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.DatLich;

public class DatLichService(
    IAppDbContext db, ICurrentUser currentUser, IHoSoService hoSoService, ILichTiemRuleEngine ruleEngine, IThongBaoService thongBaoService)
    : IDatLichService
{
    public async Task<List<CoSoDatLichResponse>> LayCoSoConChoAsync(CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var bayGio = TimeOnly.FromDateTime(GioVietNam.Now);
        return await db.CoSoYTe.Where(c => c.TrangThai)
            .Select(c => new
            {
                CoSo = c,
                NgayTrong = c.DsKhungGio
                    .Where(k => (k.Ngay > homNay || (k.Ngay == homNay && k.GioKetThuc > bayGio)) && k.SoLuongDaDat < k.SoLuongToiDa)
                    .Min(k => (DateOnly?)k.Ngay),
            })
            .Where(x => x.NgayTrong != null)
            .OrderBy(x => x.CoSo.TenCoSo)
            .Select(x => new CoSoDatLichResponse(
                x.CoSo.MaCoSo, x.CoSo.TenCoSo, x.CoSo.DiaChi, x.CoSo.MaPhuongXa, x.CoSo.PhuongXa.TenPhuongXa, x.CoSo.SoDienThoai, x.CoSo.GioLamViec,
                x.NgayTrong!.Value))
            .ToListAsync(ct);
    }

    public async Task<List<KhungGioTrongResponse>> LayKhungGioAsync(string maCoSo, KhungGioTrongQuery query, CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var bayGio = TimeOnly.FromDateTime(GioVietNam.Now);
        var tuNgay = query.TuNgay > homNay ? query.TuNgay.Value : homNay;
        var denNgay = query.DenNgay ?? tuNgay.AddDays(QuyDinhDatLich.SoNgayXemKhungGioMacDinh - 1);
        if (denNgay < tuNgay) throw new BadRequestException("Khoảng ngày không hợp lệ.");
        if (denNgay.DayNumber - tuNgay.DayNumber >= QuyDinhDatLich.SoNgayXemKhungGioToiDa)
            throw new BadRequestException($"Chỉ xem được khung giờ trong tối đa {QuyDinhDatLich.SoNgayXemKhungGioToiDa} ngày.");
        if (!await db.CoSoYTe.AnyAsync(c => c.MaCoSo == maCoSo && c.TrangThai, ct))
            throw new NotFoundException("Không tìm thấy cơ sở y tế.");

        // Khung giờ hôm nay đã kết thúc thì không hiện nữa
        return await db.KhungGio.Where(k => k.MaCoSo == maCoSo && k.Ngay >= tuNgay && k.Ngay <= denNgay
                                            && (k.Ngay > homNay || k.GioKetThuc > bayGio))
            .OrderBy(k => k.Ngay).ThenBy(k => k.GioBatDau)
            .Select(k => new KhungGioTrongResponse(
                k.MaKhungGio, k.Ngay, k.GioBatDau, k.GioKetThuc, k.SoLuongToiDa, k.SoLuongDaDat,
                k.SoLuongDaDat < k.SoLuongToiDa ? k.SoLuongToiDa - k.SoLuongDaDat : 0))
            .ToListAsync(ct);
    }

    public async Task<DatLichResponse> DatLichAsync(DatLichRequest request, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        await hoSoService.KiemTraQuyenAsync(request.MaHoSo, ct);

        var dsMaVaccine = request.DsMaVaccine.Distinct().ToList();
        var trongGio = await db.DanhSachDangKy
            .Where(x => x.MaTaiKhoan == ma && x.MaHoSo == request.MaHoSo && dsMaVaccine.Contains(x.MaVaccine))
            .Select(x => new { x.MaVaccine, x.Vaccine.Gia })
            .ToListAsync(ct);
        if (trongGio.Count != dsMaVaccine.Count)
            throw new BadRequestException("Có vaccine không còn trong danh sách tiêm của hồ sơ này, vui lòng tải lại trang.");

        var khungGio = await db.KhungGio.Where(k => k.MaKhungGio == request.MaKhungGio)
                           .Select(k => new { k.MaCoSo, k.Ngay, k.GioKetThuc, k.SoLuongDaDat, k.SoLuongToiDa, CoSoHoatDong = k.CoSo.TrangThai })
                           .FirstOrDefaultAsync(ct)
                       ?? throw new NotFoundException("Không tìm thấy khung giờ.");
        if (!DieuKienDatLich.KhungGioConDatDuoc(khungGio.Ngay, khungGio.GioKetThuc) || !khungGio.CoSoHoatDong)
            throw new BadRequestException("Khung giờ đã qua hoặc cơ sở tạm ngừng hoạt động, vui lòng chọn khung giờ khác.");
        if (khungGio.SoLuongDaDat >= khungGio.SoLuongToiDa)
            throw new ConflictException("Khung giờ đã đủ chỗ, vui lòng chọn khung giờ khác.");

        // Rule Engine kiểm tra lại theo đúng ngày hẹn (điều kiện lúc thêm vào giỏ có thể đã thay đổi)
        var dsChiTiet = new List<ChiTietPhieuDangKy>();
        var lyDo = new List<string>();
        foreach (var v in trongGio)
        {
            var kiemTra = await ruleEngine.KiemTraAsync(request.MaHoSo, v.MaVaccine, khungGio.Ngay, ct);
            if (!kiemTra.DuocTiem) lyDo.AddRange(kiemTra.LyDo);
            dsChiTiet.Add(new ChiTietPhieuDangKy
            {
                MaVaccine = v.MaVaccine, MuiThu = kiemTra.MuiThu, DonGia = v.Gia, TrangThai = TrangThaiChiTiet.ChoTiem,
            });
        }
        if (lyDo.Count > 0) throw new BadRequestException(string.Join(" ", lyDo));
        await db.KiemTraTrungPhieuDangMoAsync(request.MaHoSo, await db.LayVaccineVaBenhAsync(dsMaVaccine, ct), ct);

        var bayGio = DateTime.UtcNow;
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = ma, MaHoSo = request.MaHoSo, MaCoSo = khungGio.MaCoSo, MaKhungGio = request.MaKhungGio,
            TongTien = dsChiTiet.Sum(c => c.DonGia),
            TrangThai = TrangThaiPhieu.DaDatLich, TrangThaiThanhToan = TrangThaiThanhToanPhieu.ChuaThanhToan,
            NgayTao = bayGio, NgayCapNhat = bayGio, DsChiTietPhieuDangKy = dsChiTiet,
        };

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // Giữ chỗ bằng một câu UPDATE có điều kiện: nhiều người cùng đặt chỗ cuối thì chỉ một người được
        var giuCho = await db.KhungGio
            .Where(k => k.MaKhungGio == request.MaKhungGio && k.SoLuongDaDat < k.SoLuongToiDa)
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat + 1), ct);
        if (giuCho == 0) throw new ConflictException("Khung giờ vừa hết chỗ, vui lòng chọn khung giờ khác.");

        db.PhieuDangKy.Add(phieu);
        await db.SaveChangesAsync(ct);
        await db.DanhSachDangKy.Where(x => x.MaHoSo == request.MaHoSo && dsMaVaccine.Contains(x.MaVaccine)).ExecuteDeleteAsync(ct);
        await tx.CommitAsync(ct);

        await thongBaoService.GuiChoLeTanCoSoAsync(phieu.MaCoSo, "Có lịch hẹn tiêm mới",
            $"Phiếu {phieu.SoDon} hẹn ngày {khungGio.Ngay:dd/MM/yyyy}.", LoaiThongBao.PhieuMoi, phieu.MaPhieu, ct);
        return new DatLichResponse(phieu.MaPhieu, phieu.SoDon, phieu.TongTien);
    }

}
