using System.Text;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.QuanTriAi.Requests;
using TiemChung.Application.Dtos.QuanTriAi.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class TaiLieuAiService(
    IAppDbContext db, ICurrentUser currentUser, IFileStorage fileStorage, IKhoTriThucService khoTriThuc, IKhoTaiLieuMau khoTaiLieuMau)
    : ITaiLieuAiService
{
    private static readonly string[] DuoiHopLe = [".txt", ".md"];
    private static readonly UTF8Encoding Utf8ChatChe = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    public Task<BasePaginationResponse<TaiLieuAiResponse>> LayDanhSachAsync(TaiLieuAiQuery query, CancellationToken ct = default)
    {
        var q = db.TaiLieuAi.AsQueryable();
        if (query.LoaiTaiLieu is { } loai) q = q.Where(t => t.LoaiTaiLieu == loai);
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(t => t.TenTaiLieu.ToLower().Contains(tuKhoa));
        }
        return q.OrderByDescending(t => t.NgayTao)
            .Select(t => new TaiLieuAiResponse(
                t.MaTaiLieu, t.TenTaiLieu, t.LoaiTaiLieu, t.DuongDanFile, t.TrangThai, t.NgayTao, t.NguoiTao.HoTen))
            .ToPageAsync(query, ct);
    }

    public async Task<string> TaoAsync(TaoTaiLieuAiRequest request, string tenTep, Stream noiDung, CancellationToken ct = default)
    {
        if (!DuoiHopLe.Contains(Path.GetExtension(tenTep).ToLowerInvariant()))
            throw new BadRequestException("Chỉ nhận tệp văn bản .txt hoặc .md.");
        var vanBan = await DocVanBanAsync(noiDung, ct);
        return await LuuAsync(currentUser.Id, request.TenTaiLieu.Trim(), request.LoaiTaiLieu, tenTep, vanBan, ct);
    }

    public async Task DoiTrangThaiAsync(string maTaiLieu, bool trangThai, CancellationToken ct = default)
    {
        var taiLieu = await TimAsync(maTaiLieu, ct);
        taiLieu.TrangThai = trangThai;
        await db.SaveChangesAsync(ct);
        khoTriThuc.LamMoi();
    }

    public async Task XoaAsync(string maTaiLieu, CancellationToken ct = default)
    {
        var taiLieu = await TimAsync(maTaiLieu, ct);
        db.TaiLieuAi.Remove(taiLieu);
        await db.SaveChangesAsync(ct);
        fileStorage.Xoa(taiLieu.DuongDanFile);
        khoTriThuc.LamMoi();
    }

    public Task<int> NapTaiLieuMauAsync(CancellationToken ct = default) => NapTaiLieuMauAsync(currentUser.Id, ct);

    public async Task<int> NapTaiLieuMauAsync(string maNguoiTao, CancellationToken ct = default)
    {
        var daCo = await db.TaiLieuAi.Select(t => t.TenTaiLieu).ToListAsync(ct);
        var soMoi = 0;
        foreach (var mau in khoTaiLieuMau.LayDanhSach().Where(m => !daCo.Contains(m.TenTaiLieu)))
        {
            await LuuAsync(maNguoiTao, mau.TenTaiLieu, mau.LoaiTaiLieu, mau.TenTep, mau.NoiDung, ct);
            soMoi++;
        }
        return soMoi;
    }

    public Task<List<DoanTriThuc>> TimThuAsync(string cauHoi, CancellationToken ct = default) =>
        khoTriThuc.TimTaiLieuAsync(cauHoi, 5, ct);

    // ---------------- Hỗ trợ ----------------

    private async Task<string> LuuAsync(string maNguoiTao, string ten, string loai, string tenTep, string vanBan, CancellationToken ct)
    {
        var duongDan = await fileStorage.LuuAsync(GioiHanChat.ThuMucTaiLieu, tenTep, new MemoryStream(Utf8ChatChe.GetBytes(vanBan)), ct);
        var taiLieu = new TaiLieuAi
        {
            MaNguoiTao = maNguoiTao, TenTaiLieu = ten, LoaiTaiLieu = loai, DuongDanFile = duongDan,
            TrangThai = true, NgayTao = DateTime.UtcNow,
        };
        db.TaiLieuAi.Add(taiLieu);
        await db.SaveChangesAsync(ct);
        khoTriThuc.LamMoi();
        return taiLieu.MaTaiLieu;
    }

    /// <summary>Đọc tệp tải lên: tối đa 2 MB, phải là văn bản UTF-8 có nội dung.</summary>
    private static async Task<string> DocVanBanAsync(Stream noiDung, CancellationToken ct)
    {
        using var boNho = new MemoryStream();
        var dem = new byte[81920];
        int doc;
        while ((doc = await noiDung.ReadAsync(dem, ct)) > 0)
        {
            if (boNho.Length + doc > GioiHanChat.KichThuocTaiLieuToiDa) throw new BadRequestException("Tệp tài liệu tối đa 2 MB.");
            boNho.Write(dem, 0, doc);
        }

        string vanBan;
        try
        {
            vanBan = Utf8ChatChe.GetString(boNho.GetBuffer(), 0, (int)boNho.Length).TrimStart('﻿');
        }
        catch (DecoderFallbackException)
        {
            throw new BadRequestException("Tệp phải là văn bản mã hóa UTF-8.");
        }
        if (string.IsNullOrWhiteSpace(vanBan)) throw new BadRequestException("Tệp tài liệu không có nội dung.");
        return vanBan;
    }

    private async Task<TaiLieuAi> TimAsync(string maTaiLieu, CancellationToken ct) =>
        await db.TaiLieuAi.FirstOrDefaultAsync(t => t.MaTaiLieu == maTaiLieu, ct)
        ?? throw new NotFoundException("Không tìm thấy tài liệu.");
}
