using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.DanhMuc.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class DanhMucService(IAppDbContext db) : IDanhMucService
{
    public Task<List<NhomBenhResponse>> LayNhomBenhAsync(CancellationToken ct = default) =>
        db.NhomBenh.OrderBy(n => n.TenNhomBenh)
            .Select(n => new NhomBenhResponse(n.MaNhomBenh, n.TenNhomBenh, n.MoTa, n.DsVaccineNhomBenh.Count))
            .ToListAsync(ct);

    public Task<List<HangSanXuatResponse>> LayHangSanXuatAsync(CancellationToken ct = default) =>
        db.HangSanXuat.OrderBy(h => h.TenHang)
            .Select(h => new HangSanXuatResponse(h.MaHang, h.TenHang, h.QuocGia, h.DsVaccine.Count))
            .ToListAsync(ct);

    public Task<List<ChuongTrinhResponse>> LayChuongTrinhAsync(CancellationToken ct = default) =>
        db.ChuongTrinhTiemChung.Where(c => c.TrangThai).OrderBy(c => c.TenChuongTrinh)
            .Select(c => new ChuongTrinhResponse(
                c.MaChuongTrinh, c.TenChuongTrinh, c.LoaiChuongTrinh, c.MienPhi, c.DoTuoiTuThang, c.DoTuoiDenThang, c.MoTa))
            .ToListAsync(ct);

    // ---------------- Hãng sản xuất ----------------

    public async Task<string> TaoHangAsync(LuuHangSanXuatRequest request, CancellationToken ct = default)
    {
        var hang = new HangSanXuat();
        await GanHangAsync(hang, request, ct);
        db.HangSanXuat.Add(hang);
        await db.SaveChangesAsync(ct);
        return hang.MaHang;
    }

    public async Task CapNhatHangAsync(string maHang, LuuHangSanXuatRequest request, CancellationToken ct = default)
    {
        await GanHangAsync(await TimHangAsync(maHang, ct), request, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaHangAsync(string maHang, CancellationToken ct = default)
    {
        var hang = await TimHangAsync(maHang, ct);
        if (await db.Vaccine.AnyAsync(v => v.MaHang == maHang, ct))
            throw new ConflictException("Hãng đang có vaccine trong danh mục nên không thể xóa.");
        db.HangSanXuat.Remove(hang);
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Nhóm bệnh ----------------

    public async Task<string> TaoNhomBenhAsync(LuuNhomBenhRequest request, CancellationToken ct = default)
    {
        var nhomBenh = new NhomBenh();
        await GanNhomBenhAsync(nhomBenh, request, ct);
        db.NhomBenh.Add(nhomBenh);
        await db.SaveChangesAsync(ct);
        return nhomBenh.MaNhomBenh;
    }

    public async Task CapNhatNhomBenhAsync(string maNhomBenh, LuuNhomBenhRequest request, CancellationToken ct = default)
    {
        await GanNhomBenhAsync(await TimNhomBenhAsync(maNhomBenh, ct), request, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaNhomBenhAsync(string maNhomBenh, CancellationToken ct = default)
    {
        var nhomBenh = await TimNhomBenhAsync(maNhomBenh, ct);
        if (await db.VaccineNhomBenh.AnyAsync(x => x.MaNhomBenh == maNhomBenh, ct))
            throw new ConflictException("Nhóm bệnh đang được gắn với vaccine nên không thể xóa.");
        db.NhomBenh.Remove(nhomBenh);
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Hỗ trợ ----------------

    private async Task<HangSanXuat> TimHangAsync(string maHang, CancellationToken ct) =>
        await db.HangSanXuat.FirstOrDefaultAsync(h => h.MaHang == maHang, ct)
        ?? throw new NotFoundException("Không tìm thấy hãng sản xuất.");

    private async Task<NhomBenh> TimNhomBenhAsync(string maNhomBenh, CancellationToken ct) =>
        await db.NhomBenh.FirstOrDefaultAsync(n => n.MaNhomBenh == maNhomBenh, ct)
        ?? throw new NotFoundException("Không tìm thấy nhóm bệnh.");

    private async Task GanHangAsync(HangSanXuat hang, LuuHangSanXuatRequest r, CancellationToken ct)
    {
        var ten = r.TenHang.Trim();
        if (await db.HangSanXuat.AnyAsync(h => h.MaHang != hang.MaHang && h.TenHang.ToLower() == ten.ToLower(), ct))
            throw new ConflictException("Đã có hãng sản xuất cùng tên.");
        hang.TenHang = ten;
        hang.QuocGia = string.IsNullOrWhiteSpace(r.QuocGia) ? null : r.QuocGia.Trim();
    }

    private async Task GanNhomBenhAsync(NhomBenh nhomBenh, LuuNhomBenhRequest r, CancellationToken ct)
    {
        var ten = r.TenNhomBenh.Trim();
        if (await db.NhomBenh.AnyAsync(n => n.MaNhomBenh != nhomBenh.MaNhomBenh && n.TenNhomBenh.ToLower() == ten.ToLower(), ct))
            throw new ConflictException("Đã có nhóm bệnh cùng tên.");
        nhomBenh.TenNhomBenh = ten;
        nhomBenh.MoTa = string.IsNullOrWhiteSpace(r.MoTa) ? null : r.MoTa.Trim();
    }
}
