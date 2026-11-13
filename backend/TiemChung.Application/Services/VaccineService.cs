using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Vaccine.Requests;
using TiemChung.Application.Dtos.Vaccine.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class VaccineService(IAppDbContext db, IFileStorage fileStorage) : IVaccineService
{
    // ---------------- Công khai ----------------

    public Task<BasePaginationResponse<VaccineTomTatResponse>> TimKiemAsync(VaccineQuery query, CancellationToken ct = default) =>
        Loc(db.Vaccine.Where(v => v.TrangThai), query)
            .OrderBy(v => v.TenVaccine)
            .Select(ToTomTat)
            .ToPageAsync(query, ct);

    public async Task<VaccineChiTietResponse> LayChiTietAsync(string maVaccine, CancellationToken ct = default) =>
        await db.Vaccine.Where(v => v.MaVaccine == maVaccine && v.TrangThai).Select(ToChiTiet).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Không tìm thấy vaccine.");

    // ---------------- Quản trị ----------------

    public Task<BasePaginationResponse<VaccineTomTatResponse>> LayDanhSachQuanTriAsync(
        QuanTriVaccineQuery query, CancellationToken ct = default)
    {
        var q = Loc(db.Vaccine, query);
        if (query.MaHang is { } maHang) q = q.Where(v => v.MaHang == maHang);
        if (query.TrangThai is { } trangThai) q = q.Where(v => v.TrangThai == trangThai);
        return q.OrderBy(v => v.TenVaccine).Select(ToTomTat).ToPageAsync(query, ct);
    }

    public async Task<VaccineChiTietResponse> LayChiTietQuanTriAsync(string maVaccine, CancellationToken ct = default) =>
        await db.Vaccine.Where(v => v.MaVaccine == maVaccine).Select(ToChiTiet).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Không tìm thấy vaccine.");

    public async Task<string> TaoAsync(LuuVaccineRequest request, CancellationToken ct = default)
    {
        var vaccine = new Vaccine();
        await GanDuLieuAsync(vaccine, request, ct);
        db.Vaccine.Add(vaccine);
        await db.SaveChangesAsync(ct);
        return vaccine.MaVaccine;
    }

    public async Task CapNhatAsync(string maVaccine, LuuVaccineRequest request, CancellationToken ct = default)
    {
        var vaccine = await db.Vaccine.Include(v => v.DsVaccineNhomBenh).Include(v => v.DsPhacDoTiem)
                          .FirstOrDefaultAsync(v => v.MaVaccine == maVaccine, ct)
                      ?? throw new NotFoundException("Không tìm thấy vaccine.");
        if (request.MaHang != vaccine.MaHang || request.MaChuongTrinh != vaccine.MaChuongTrinh)
            throw new BadRequestException(
                "Không thể đổi hãng sản xuất hoặc chương trình của vaccine vì chúng là một phần mã vaccine. Hãy tạo vaccine mới.");
        await GanDuLieuAsync(vaccine, request, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task DoiTrangThaiAsync(string maVaccine, bool trangThai, CancellationToken ct = default)
    {
        var vaccine = await TimAsync(maVaccine, ct);
        vaccine.TrangThai = trangThai;
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maVaccine, CancellationToken ct = default)
    {
        var vaccine = await db.Vaccine.Include(v => v.DsVaccineNhomBenh).Include(v => v.DsPhacDoTiem)
                          .FirstOrDefaultAsync(v => v.MaVaccine == maVaccine, ct)
                      ?? throw new NotFoundException("Không tìm thấy vaccine.");
        if (await DangDuocSuDungAsync(maVaccine, ct))
            throw new ConflictException("Vaccine đã có dữ liệu liên quan (phiếu, lô, lịch sử tiêm…) nên không thể xóa. Hãy ngừng cung cấp vaccine.");

        db.VaccineNhomBenh.RemoveRange(vaccine.DsVaccineNhomBenh);
        db.PhacDoTiem.RemoveRange(vaccine.DsPhacDoTiem);
        db.Vaccine.Remove(vaccine);
        await db.SaveChangesAsync(ct);
        if (vaccine.HinhAnh != null) fileStorage.Xoa(vaccine.HinhAnh);
    }

    public async Task<string> CapNhatHinhAnhAsync(
        string maVaccine, string tenTep, long kichThuoc, Stream noiDung, CancellationToken ct = default)
    {
        if (!AnhVaccine.DuoiChoPhep.Contains(Path.GetExtension(tenTep).ToLowerInvariant()))
            throw new BadRequestException("Chỉ nhận ảnh định dạng JPG, PNG hoặc WEBP.");
        if (kichThuoc <= 0) throw new BadRequestException("Tệp ảnh rỗng.");
        if (kichThuoc > AnhVaccine.DungLuongToiDa) throw new BadRequestException("Ảnh tối đa 2MB.");

        var vaccine = await TimAsync(maVaccine, ct);
        var anhCu = vaccine.HinhAnh;
        vaccine.HinhAnh = await fileStorage.LuuAsync(AnhVaccine.ThuMuc, tenTep, noiDung, ct);
        await db.SaveChangesAsync(ct);
        if (anhCu != null) fileStorage.Xoa(anhCu);
        return vaccine.HinhAnh;
    }

    // ---------------- Hỗ trợ ----------------

    private async Task<Vaccine> TimAsync(string maVaccine, CancellationToken ct) =>
        await db.Vaccine.FirstOrDefaultAsync(v => v.MaVaccine == maVaccine, ct)
        ?? throw new NotFoundException("Không tìm thấy vaccine.");

    private static IQueryable<Vaccine> Loc(IQueryable<Vaccine> q, VaccineQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(v => v.TenVaccine.ToLower().Contains(tuKhoa)
                             || v.DsVaccineNhomBenh.Any(n => n.NhomBenh.TenNhomBenh.ToLower().Contains(tuKhoa)));
        }
        if (query.MaNhomBenh is { } maNhomBenh) q = q.Where(v => v.DsVaccineNhomBenh.Any(n => n.MaNhomBenh == maNhomBenh));
        if (!string.IsNullOrEmpty(query.LoaiChuongTrinh)) q = q.Where(v => v.ChuongTrinh.LoaiChuongTrinh == query.LoaiChuongTrinh);
        if (query.TuoiThang is { } tuoi)
            q = q.Where(v => (v.DoTuoiTu == null || v.DoTuoiTu <= tuoi) && (v.DoTuoiDen == null || v.DoTuoiDen >= tuoi));
        return q;
    }

    private async Task<bool> DangDuocSuDungAsync(string ma, CancellationToken ct) =>
        await db.ChiTietPhieuDangKy.AnyAsync(x => x.MaVaccine == ma, ct)
        || await db.LichSuTiem.AnyAsync(x => x.MaVaccine == ma, ct)
        || await db.LoVaccine.AnyAsync(x => x.MaVaccine == ma, ct)
        || await db.DotTiemVaccine.AnyAsync(x => x.MaVaccine == ma, ct)
        || await db.LichTiemChuongTrinh.AnyAsync(x => x.MaVaccine == ma, ct)
        || await db.DanhSachDangKy.AnyAsync(x => x.MaVaccine == ma, ct)
        || await db.VaccineQuanTam.AnyAsync(x => x.MaVaccine == ma, ct)
        || await db.KetQuaGoiYLich.AnyAsync(x => x.MaVaccine == ma, ct);

    private async Task GanDuLieuAsync(Vaccine v, LuuVaccineRequest r, CancellationToken ct)
    {
        var ten = r.TenVaccine.Trim();
        if (r.DoTuoiTu > r.DoTuoiDen) throw new BadRequestException("Độ tuổi bắt đầu phải nhỏ hơn hoặc bằng độ tuổi kết thúc.");
        if (await db.Vaccine.AnyAsync(x => x.MaVaccine != v.MaVaccine && x.TenVaccine.ToLower() == ten.ToLower(), ct))
            throw new ConflictException("Đã có vaccine cùng tên.");
        if (!await db.HangSanXuat.AnyAsync(h => h.MaHang == r.MaHang, ct))
            throw new BadRequestException("Hãng sản xuất không tồn tại.");
        var chuongTrinh = await db.ChuongTrinhTiemChung.FirstOrDefaultAsync(c => c.MaChuongTrinh == r.MaChuongTrinh, ct)
                          ?? throw new BadRequestException("Chương trình tiêm chủng không tồn tại.");
        if (chuongTrinh.MienPhi && r.Gia > 0)
            throw new BadRequestException("Vaccine thuộc chương trình miễn phí phải có giá 0 đ.");
        var dsMaNhomBenh = r.DsMaNhomBenh.Distinct().ToList();
        if (await db.NhomBenh.CountAsync(n => dsMaNhomBenh.Contains(n.MaNhomBenh), ct) != dsMaNhomBenh.Count)
            throw new BadRequestException("Có nhóm bệnh không tồn tại.");

        v.TenVaccine = ten;
        v.MaHang = r.MaHang;
        v.MaChuongTrinh = r.MaChuongTrinh;
        v.NguonGoc = string.IsNullOrWhiteSpace(r.NguonGoc) ? null : r.NguonGoc.Trim();
        v.DoTuoiTu = r.DoTuoiTu;
        v.DoTuoiDen = r.DoTuoiDen;
        v.Gia = r.Gia;
        v.ChongChiDinh = r.ChongChiDinh?.Trim();
        v.MoTa = r.MoTa?.Trim();
        v.TrangThai = r.TrangThai;
        v.DonViTinh = r.DonViTinh;
        v.SoLieuMoiDonVi = r.SoLieuMoiDonVi;
        v.LieuLuong = r.LieuLuong;
        v.DuongDung = r.DuongDung;
        v.SoMui = r.DsPhacDo.Count;

        // Nhóm bệnh: khóa chính ghép (vaccine, nhóm bệnh) nên chỉ xóa/thêm phần thay đổi
        db.VaccineNhomBenh.RemoveRange(v.DsVaccineNhomBenh.Where(x => !dsMaNhomBenh.Contains(x.MaNhomBenh)).ToList());
        var daCo = v.DsVaccineNhomBenh.Select(x => x.MaNhomBenh).ToHashSet();
        foreach (var ma in dsMaNhomBenh.Where(ma => !daCo.Contains(ma)))
            v.DsVaccineNhomBenh.Add(new VaccineNhomBenh { MaNhomBenh = ma });

        // Phác đồ: mũi thứ theo thứ tự trong danh sách. Mã phác đồ = {mã vaccine}-M{mũi} nên sửa tại chỗ
        // mũi đã có, chỉ thêm mũi mới / xóa mũi thừa (xóa rồi thêm lại sẽ trùng mã trong cùng lần lưu).
        db.PhacDoTiem.RemoveRange(v.DsPhacDoTiem.Where(x => x.MuiThu > r.DsPhacDo.Count).ToList());
        foreach (var (p, i) in r.DsPhacDo.Select((p, i) => (p, i)))
        {
            var mui = v.DsPhacDoTiem.FirstOrDefault(x => x.MuiThu == i + 1);
            if (mui is null) v.DsPhacDoTiem.Add(mui = new PhacDoTiem { MuiThu = i + 1 });
            mui.KhoangCachNgay = p.KhoangCachNgay;
            mui.DoTuoiToiThieu = p.DoTuoiToiThieu;
            mui.GhiChu = p.GhiChu?.Trim();
        }
    }

    private static readonly Expression<Func<Vaccine, VaccineTomTatResponse>> ToTomTat = v => new VaccineTomTatResponse(
        v.MaVaccine, v.TenVaccine, v.MaHang, v.Hang.TenHang, v.MaChuongTrinh, v.ChuongTrinh.TenChuongTrinh,
        v.ChuongTrinh.LoaiChuongTrinh,
        v.DsVaccineNhomBenh.OrderBy(n => n.NhomBenh.TenNhomBenh)
            .Select(n => new NhomBenhTomTatResponse(n.MaNhomBenh, n.NhomBenh.TenNhomBenh)).ToList(),
        v.DoTuoiTu, v.DoTuoiDen, v.SoMui, v.Gia, v.HinhAnh, v.TrangThai);

    private static readonly Expression<Func<Vaccine, VaccineChiTietResponse>> ToChiTiet = v => new VaccineChiTietResponse(
        v.MaVaccine, v.TenVaccine, v.MaHang, v.Hang.TenHang, v.Hang.QuocGia, v.MaChuongTrinh, v.ChuongTrinh.TenChuongTrinh,
        v.ChuongTrinh.LoaiChuongTrinh, v.NguonGoc, v.DoTuoiTu, v.DoTuoiDen, v.SoMui, v.Gia, v.ChongChiDinh, v.MoTa, v.HinhAnh,
        v.TrangThai,
        v.DsVaccineNhomBenh.OrderBy(n => n.NhomBenh.TenNhomBenh)
            .Select(n => new NhomBenhTomTatResponse(n.MaNhomBenh, n.NhomBenh.TenNhomBenh)).ToList(),
        v.DsPhacDoTiem.OrderBy(p => p.MuiThu)
            .Select(p => new PhacDoResponse(p.MaPhacDo, p.MuiThu, p.KhoangCachNgay, p.DoTuoiToiThieu, p.GhiChu)).ToList(),
        v.DonViTinh, v.SoLieuMoiDonVi, v.LieuLuong, v.DuongDung);
}
