using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.TaiCoSo;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services.DatLich;

public class PhieuQuaHanService(IAppDbContext db, IThongBaoService thongBaoService) : IPhieuQuaHanService
{
    public async Task<int> DongPhieuQuaHanAsync(string? maDot = null, CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var q = db.PhieuDangKy.Where(p => p.TrangThai == TrangThaiPhieu.DaDatLich);
        q = maDot is not null
            ? q.Where(p => p.MaDot == maDot)
            : q.Where(p => (p.KhungGio != null && p.KhungGio.Ngay < homNay)
                           || (p.Dot != null && (p.Dot.NgayKetThuc < homNay || p.Dot.TrangThai == TrangThaiDot.DaKetThuc)));
        var dsPhieu = await q.Include(p => p.HoSo).Include(p => p.DsChiTietPhieuDangKy).Include(p => p.DsThanhToan)
            .ToListAsync(ct);
        if (dsPhieu.Count == 0) return 0;

        var thongBao = new List<TaoThongBaoRequest>();
        foreach (var phieu in dsPhieu)
        {
            phieu.TrangThai = TrangThaiPhieu.QuaHan;
            phieu.LyDo = phieu.MaDot is null
                ? "Quá ngày hẹn nhưng không đến tiêm."
                : "Đợt tiêm đã kết thúc nhưng không đến tiêm.";
            phieu.NgayCapNhat = DateTime.UtcNow;
            foreach (var c in phieu.DsChiTietPhieuDangKy.Where(c => QuyDinhDatLich.ChiTietDangCho.Contains(c.TrangThai)))
                c.TrangThai = TrangThaiChiTiet.DaHuy;
            var soTienHoan = PhieuTaiCoSo.HoanTienPhanChuaTiem(phieu);
            thongBao.Add(new TaoThongBaoRequest(
                phieu.MaTaiKhoan, "Lịch hẹn tiêm đã quá hạn",
                $"Phiếu {phieu.SoDon} tiêm cho {phieu.HoSo.HoTen} đã quá hạn vì không đến tiêm. "
                + "Bạn có thể đặt lịch mới khi cần." + PhieuTaiCoSo.CauHoanTien(soTienHoan),
                LoaiThongBao.HeThong, phieu.MaPhieu));
        }
        await db.SaveChangesAsync(ct);
        await thongBaoService.TaoNhieuAsync(thongBao, ct);
        return dsPhieu.Count;
    }
}
