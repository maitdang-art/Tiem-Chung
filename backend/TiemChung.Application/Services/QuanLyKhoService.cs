using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.KhoVaccine.Requests;
using TiemChung.Application.Dtos.KhoVaccine.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class QuanLyKhoService(IAppDbContext db, ICurrentUser currentUser) : IQuanLyKhoService
{
    public Task<BasePaginationResponse<LoVaccineResponse>> LayDanhSachAsync(KhoVaccineQuery query, CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var q = TheoCoSo(query.MaCoSo);
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(l => l.SoLo.ToLower().Contains(tuKhoa) || l.Vaccine.TenVaccine.ToLower().Contains(tuKhoa));
        }
        if (query.MaVaccine is { } maVaccine) q = q.Where(l => l.MaVaccine == maVaccine);
        if (query.SapHetHan == true) q = q.Where(SapHetHan(homNay));
        if (query.HetHang == true) q = q.Where(l => l.SoLuongTon == 0);

        return q.OrderBy(l => l.HanSuDung).ThenBy(l => l.Vaccine.TenVaccine)
            .Select(ToResponse(homNay))
            .ToPageAsync(query, ct);
    }

    public async Task<TraCuuSoLoResponse?> TraCuuSoLoAsync(string maVaccine, string soLo, string? maCoSo, CancellationToken ct = default)
    {
        var dsLo = await db.LoVaccine.Where(l => l.MaVaccine == maVaccine && l.SoLo == soLo.Trim())
            .Select(l => new { l.MaLo, l.MaCoSo, l.NgaySanXuat, l.HanSuDung, l.DonViTinh, l.SoLieuMoiDonVi, l.SoLuongTon })
            .ToListAsync(ct);
        if (dsLo.Count == 0) return null;
        var taiCoSo = dsLo.FirstOrDefault(l => l.MaCoSo == maCoSo);
        var mau = taiCoSo ?? dsLo[0];
        return new TraCuuSoLoResponse(mau.NgaySanXuat, mau.HanSuDung, mau.DonViTinh, mau.SoLieuMoiDonVi, taiCoSo?.MaLo, taiCoSo?.SoLuongTon);
    }

    public async Task<string> NhapLoAsync(NhapLoRequest request, CancellationToken ct = default)
    {
        var vaccine = await db.Vaccine.Where(v => v.MaVaccine == request.MaVaccine)
                          .Select(v => new { v.DonViTinh, v.SoLieuMoiDonVi, v.ChuongTrinh.LoaiChuongTrinh })
                          .FirstOrDefaultAsync(ct)
                      ?? throw new BadRequestException("Vaccine không tồn tại.");
        if (!await db.CoSoYTe.AnyAsync(c => c.MaCoSo == request.MaCoSo, ct))
            throw new BadRequestException("Cơ sở y tế không tồn tại.");
        if (request.HanSuDung <= GioVietNam.Today) throw new BadRequestException("Lô vaccine đã hết hạn sử dụng.");
        var ngayNhap = request.NgayNhap ?? GioVietNam.Today;
        if (ngayNhap > GioVietNam.Today) throw new BadRequestException("Ngày nhập không được ở tương lai.");
        KiemTraNgaySanXuat(request.NgaySanXuat, request.HanSuDung);

        var soLo = request.SoLo.Trim();
        var donViTinh = request.DonViTinh ?? vaccine.DonViTinh;
        var soLieuMoiDonVi = request.SoLieuMoiDonVi ?? vaccine.SoLieuMoiDonVi;
        var soLieu = request.SoDonVi * soLieuMoiDonVi;
        await KiemTraCungLoSanXuatAsync(null, request.MaVaccine, soLo, request.NgaySanXuat, request.HanSuDung, ct);

        // Cùng lô về thêm tại cùng cơ sở: cộng dồn vào lô đã có
        var loCu = await db.LoVaccine.FirstOrDefaultAsync(
            l => l.MaVaccine == request.MaVaccine && l.MaCoSo == request.MaCoSo && l.SoLo == soLo, ct);
        if (loCu is not null)
        {
            if (!request.CongDon)
                throw new ConflictException(
                    $"Số lô {soLo} đã có tại cơ sở (còn {loCu.SoLuongTon} liều). Chọn cộng thêm vào lô đã có để nhập bổ sung.");
            if (loCu.DonViTinh != donViTinh || loCu.SoLieuMoiDonVi != soLieuMoiDonVi)
                throw new BadRequestException("Cùng một lô sản xuất phải cùng quy cách đóng gói với lần nhập trước.");
            loCu.SoLuongNhap += soLieu;
            loCu.SoLuongTon += soLieu;
            await db.SaveChangesAsync(ct);
            return loCu.MaLo;
        }

        var lo = new LoVaccine
        {
            MaVaccine = request.MaVaccine, MaCoSo = request.MaCoSo, SoLo = soLo, NgaySanXuat = request.NgaySanXuat,
            HanSuDung = request.HanSuDung, NgayNhap = ngayNhap,
            // Vaccine TCMR do Nhà nước cấp phát; vaccine dịch vụ do cơ sở mua
            NguonCap = vaccine.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr ? NguonCap.NhaNuocCap : NguonCap.Mua,
            SoLuongNhap = soLieu, SoLuongTon = soLieu, DonViTinh = donViTinh, SoLieuMoiDonVi = soLieuMoiDonVi, SoLieuHuy = 0,
        };
        db.LoVaccine.Add(lo);
        await db.SaveChangesAsync(ct);
        return lo.MaLo;
    }

    public async Task CapNhatAsync(string maLo, CapNhatLoRequest request, CancellationToken ct = default)
    {
        var lo = await TimAsync(maLo, ct);
        if (request.NgayNhap > GioVietNam.Today) throw new BadRequestException("Ngày nhập không được ở tương lai.");
        KiemTraNgaySanXuat(request.NgaySanXuat, request.HanSuDung);
        await KiemTraCungLoSanXuatAsync(maLo, lo.MaVaccine, lo.SoLo, request.NgaySanXuat, request.HanSuDung, ct);

        lo.NgaySanXuat = request.NgaySanXuat;
        lo.HanSuDung = request.HanSuDung;
        lo.NgayNhap = request.NgayNhap;
        await db.SaveChangesAsync(ct);
    }

    public async Task BaoHuyLieuAsync(string maLo, BaoHuyLieuRequest request, CancellationToken ct = default)
    {
        var lo = await TimAsync(maLo, ct);
        var nguoiBao = currentUser.Id;
        var tenNguoiBao = await db.TaiKhoan.Where(t => t.MaTaiKhoan == nguoiBao).Select(t => t.HoTen).FirstAsync(ct);
        var dong = $"{GioVietNam.Today:dd/MM/yyyy}: hủy {request.SoLieu} liều – {request.LyDo.Trim().TrimEnd('.')} ({tenNguoiBao})";
        // UPDATE có điều kiện: không để tồn âm khi cùng lúc có người tiêm bằng lô này
        var daTru = await db.LoVaccine.Where(l => l.MaLo == maLo && l.SoLuongTon >= request.SoLieu)
            .ExecuteUpdateAsync(s => s
                .SetProperty(l => l.SoLuongTon, l => l.SoLuongTon - request.SoLieu)
                .SetProperty(l => l.SoLieuHuy, l => l.SoLieuHuy + request.SoLieu)
                .SetProperty(l => l.LyDoHuy, l => l.LyDoHuy == null ? dong : l.LyDoHuy + "\n" + dong), ct);
        if (daTru == 0) throw new ConflictException($"Lô chỉ còn {lo.SoLuongTon} liều, không thể hủy {request.SoLieu} liều.");
        // Đồng bộ bản ghi đang theo dõi với dữ liệu vừa cập nhật trực tiếp trong CSDL
        lo.SoLuongTon -= request.SoLieu;
        lo.SoLieuHuy += request.SoLieu;
        lo.LyDoHuy = lo.LyDoHuy is null ? dong : lo.LyDoHuy + "\n" + dong;
    }

    public async Task XoaAsync(string maLo, CancellationToken ct = default)
    {
        var lo = await TimAsync(maLo, ct);
        if (lo.SoLuongTon != lo.SoLuongNhap || await db.LichSuTiem.AnyAsync(l => l.MaLo == maLo, ct))
            throw new ConflictException("Lô đã xuất dùng hoặc đã báo hủy liều nên không thể xóa.");
        db.LoVaccine.Remove(lo);
        await db.SaveChangesAsync(ct);
    }

    public async Task<CanhBaoKhoResponse> LayCanhBaoAsync(string? maCoSo, CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var lo = TheoCoSo(maCoSo);
        var soLoSapHetHan = await lo.CountAsync(SapHetHan(homNay), ct);
        var soLoDaHetHan = await lo.CountAsync(l => l.SoLuongTon > 0 && l.HanSuDung < homNay, ct);
        var soLoHetHang = await lo.CountAsync(l => l.SoLuongTon == 0, ct);

        // Tồn thấp: cộng tồn các lô còn hạn của từng vaccine (đang cung cấp) tại từng cơ sở
        var dsTonThap = await lo.Where(l => l.Vaccine.TrangThai)
            .GroupBy(l => new { l.MaVaccine, l.Vaccine.TenVaccine, l.MaCoSo, l.CoSo.TenCoSo })
            .Select(g => new { g.Key, SoLuongTon = g.Sum(l => l.HanSuDung >= homNay ? l.SoLuongTon : 0) })
            .Where(x => x.SoLuongTon <= CanhBaoKho.TonThap)
            .OrderBy(x => x.SoLuongTon).ThenBy(x => x.Key.TenVaccine)
            .Select(x => new TonKhoThapResponse(x.Key.MaVaccine, x.Key.TenVaccine, x.Key.MaCoSo, x.Key.TenCoSo, x.SoLuongTon))
            .ToListAsync(ct);

        var nguong = homNay.AddDays(CanhBaoKho.SoNgaySapHetHan);
        var dsLoCanXuLy = await lo.Where(l => l.SoLuongTon > 0 && l.HanSuDung <= nguong)
            .OrderBy(l => l.HanSuDung)
            .Select(ToResponse(homNay))
            .ToListAsync(ct);

        return new CanhBaoKhoResponse(soLoSapHetHan, soLoDaHetHan, soLoHetHang, dsTonThap, dsLoCanXuLy);
    }

    // ---------------- Hỗ trợ ----------------

    private IQueryable<LoVaccine> TheoCoSo(string? maCoSo) =>
        maCoSo is { } ma ? db.LoVaccine.Where(l => l.MaCoSo == ma) : db.LoVaccine;

    private async Task<LoVaccine> TimAsync(string maLo, CancellationToken ct) =>
        await db.LoVaccine.FirstOrDefaultAsync(l => l.MaLo == maLo, ct)
        ?? throw new NotFoundException("Không tìm thấy lô vaccine.");

    /// <summary>
    /// Một số lô = một mẻ sản xuất của nhà sản xuất, có thể phân phối cho nhiều cơ sở,
    /// nên mọi bản ghi cùng vaccine + số lô phải cùng ngày sản xuất và hạn dùng.
    /// </summary>
    private async Task KiemTraCungLoSanXuatAsync(
        string? boQuaMaLo, string maVaccine, string soLo, DateOnly? ngaySanXuat, DateOnly hanSuDung, CancellationToken ct)
    {
        var khac = await db.LoVaccine.Where(l => l.MaLo != boQuaMaLo && l.MaVaccine == maVaccine && l.SoLo == soLo)
            .Select(l => new { l.NgaySanXuat, l.HanSuDung, l.CoSo.TenCoSo }).FirstOrDefaultAsync(ct);
        if (khac is null) return;
        if (khac.HanSuDung != hanSuDung || (khac.NgaySanXuat is not null && ngaySanXuat is not null && khac.NgaySanXuat != ngaySanXuat))
            throw new BadRequestException(
                $"Số lô {soLo} đã có tại {khac.TenCoSo} với hạn dùng {khac.HanSuDung:dd/MM/yyyy}"
                + (khac.NgaySanXuat is { } nsx ? $", ngày sản xuất {nsx:dd/MM/yyyy}" : "")
                + ". Cùng một lô phải cùng ngày sản xuất và hạn dùng – vui lòng kiểm tra lại.");
    }

    private static void KiemTraNgaySanXuat(DateOnly? ngaySanXuat, DateOnly hanSuDung)
    {
        if (ngaySanXuat > GioVietNam.Today) throw new BadRequestException("Ngày sản xuất không được ở tương lai.");
        if (ngaySanXuat >= hanSuDung) throw new BadRequestException("Hạn sử dụng phải sau ngày sản xuất.");
    }

    /// <summary>Lô còn hàng, chưa hết hạn nhưng sẽ hết hạn trong số ngày cảnh báo.</summary>
    private static Expression<Func<LoVaccine, bool>> SapHetHan(DateOnly homNay)
    {
        var nguong = homNay.AddDays(CanhBaoKho.SoNgaySapHetHan);
        return l => l.SoLuongTon > 0 && l.HanSuDung >= homNay && l.HanSuDung <= nguong;
    }

    private static Expression<Func<LoVaccine, LoVaccineResponse>> ToResponse(DateOnly homNay)
    {
        var nguong = homNay.AddDays(CanhBaoKho.SoNgaySapHetHan);
        return l => new LoVaccineResponse(
            l.MaLo, l.MaVaccine, l.Vaccine.TenVaccine, l.MaCoSo, l.CoSo.TenCoSo, l.SoLo, l.NgaySanXuat, l.HanSuDung, l.NgayNhap,
            l.NguonCap, l.SoLuongNhap, l.SoLuongTon, l.DonViTinh, l.SoLieuMoiDonVi, l.SoLieuHuy, l.LyDoHuy,
            l.HanSuDung < homNay, l.HanSuDung >= homNay && l.HanSuDung <= nguong, l.DsLichSuTiem.Any());
    }
}
