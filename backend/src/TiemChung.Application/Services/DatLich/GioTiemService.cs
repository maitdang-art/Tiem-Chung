using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.DatLich;

public class GioTiemService(IAppDbContext db, ICurrentUser currentUser, IHoSoService hoSoService, ILichTiemRuleEngine ruleEngine)
    : IGioTiemService
{
    public async Task<List<GioTiemHoSoResponse>> LayCuaToiAsync(CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var dong = await db.DanhSachDangKy.Where(x => x.MaTaiKhoan == ma)
            .OrderBy(x => x.HoSo.QuanHe != QuanHe.BanThan).ThenBy(x => x.HoSo.NgaySinh).ThenBy(x => x.NgayThem)
            .Select(x => new
            {
                x.MaHoSo, x.HoSo.HoTen, x.HoSo.NgaySinh, x.HoSo.QuanHe,
                x.MaVaccine, x.Vaccine.TenVaccine, x.Vaccine.HinhAnh, x.Vaccine.Gia, x.NgayThem,
            })
            .ToListAsync(ct);

        var homNay = GioVietNam.Today;
        var ketQua = new List<GioTiemHoSoResponse>();
        foreach (var nhom in dong.GroupBy(x => x.MaHoSo))
        {
            var dsVaccine = new List<GioTiemVaccineResponse>();
            foreach (var x in nhom)
            {
                var dieuKien = await ruleEngine.KiemTraAsync(x.MaHoSo, x.MaVaccine, homNay, ct);
                dsVaccine.Add(new GioTiemVaccineResponse(x.MaVaccine, x.TenVaccine, x.HinhAnh, x.Gia, x.NgayThem, dieuKien));
            }
            var h = nhom.First();
            ketQua.Add(new GioTiemHoSoResponse(
                h.MaHoSo, h.HoTen, h.NgaySinh, GioVietNam.TuoiThang(h.NgaySinh, homNay), h.QuanHe, dsVaccine.Sum(v => v.Gia), dsVaccine));
        }
        return ketQua;
    }

    public Task<int> DemAsync(CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        return db.DanhSachDangKy.CountAsync(x => x.MaTaiKhoan == ma, ct);
    }

    public async Task ThemAsync(ThemVaoGioRequest request, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        await hoSoService.KiemTraQuyenAsync(request.MaHoSo, ct);

        var vaccine = await db.Vaccine.Where(v => v.MaVaccine == request.MaVaccine)
                          .Select(v => new { v.TenVaccine, v.ChuongTrinh.LoaiChuongTrinh })
                          .FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Không tìm thấy vaccine.");
        if (vaccine.LoaiChuongTrinh != LoaiChuongTrinh.DichVu)
            throw new BadRequestException(
                $"{vaccine.TenVaccine} thuộc chương trình tiêm chủng mở rộng (miễn phí), vui lòng đăng ký theo đợt tiêm tại trạm y tế.");
        if (await db.DanhSachDangKy.AnyAsync(x => x.MaHoSo == request.MaHoSo && x.MaVaccine == request.MaVaccine, ct))
            throw new ConflictException($"{vaccine.TenVaccine} đã có trong danh sách tiêm của hồ sơ này.");

        await KiemTraDieuKienTiemAsync(request.MaHoSo, request.MaVaccine, ct);
        await KiemTraTrungBenhAsync(request, ct);

        db.DanhSachDangKy.Add(new DanhSachDangKy
        {
            MaHoSo = request.MaHoSo, MaVaccine = request.MaVaccine, MaTaiKhoan = ma, NgayThem = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maHoSo, string maVaccine, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var soDong = await db.DanhSachDangKy.Where(x => x.MaTaiKhoan == ma && x.MaHoSo == maHoSo && x.MaVaccine == maVaccine)
            .ExecuteDeleteAsync(ct);
        if (soDong == 0) throw new NotFoundException("Không tìm thấy vaccine trong danh sách tiêm.");
    }

    // ---------------- Hỗ trợ ----------------

    /// <summary>
    /// Rule Engine kiểm tra nếu tiêm từ hôm nay. Nếu chỉ vướng thời điểm (chưa đủ tuổi, chưa đủ khoảng cách mũi) và ngày sớm nhất
    /// còn trong khoảng đặt lịch được thì vẫn cho vào giỏ – người dân chọn ngày hẹn từ ngày đó trở đi.
    /// </summary>
    private async Task KiemTraDieuKienTiemAsync(string maHoSo, string maVaccine, CancellationToken ct)
    {
        var homNay = GioVietNam.Today;
        var ketQua = await ruleEngine.KiemTraAsync(maHoSo, maVaccine, homNay, ct);
        if (!ketQua.DuocTiem && ketQua.NgaySomNhat is { } somNhat && somNhat <= homNay.AddDays(QuyDinhDatLich.SoNgayXemKhungGioToiDa))
        {
            var tuNgaySomNhat = await ruleEngine.KiemTraAsync(maHoSo, maVaccine, somNhat, ct);
            if (tuNgaySomNhat.DuocTiem) return;
        }
        if (!ketQua.DuocTiem) throw new BadRequestException(string.Join(" ", ketQua.LyDo));
    }

    private async Task KiemTraTrungBenhAsync(ThemVaoGioRequest request, CancellationToken ct)
    {
        var moi = await db.LayVaccineVaBenhAsync([request.MaVaccine], ct);
        var maTrongGio = await db.DanhSachDangKy.Where(x => x.MaHoSo == request.MaHoSo).Select(x => x.MaVaccine).ToListAsync(ct);
        var trung = DieuKienDatLich.TimTrung(moi, await db.LayVaccineVaBenhAsync(maTrongGio, ct));
        if (trung is not null)
            throw new ConflictException(
                $"{trung.Moi.TenVaccine} phòng trùng bệnh ({string.Join(", ", trung.BenhChung)}) với {trung.DaCo.TenVaccine} " +
                "đã có trong danh sách tiêm của hồ sơ này.");

        await db.KiemTraTrungPhieuDangMoAsync(request.MaHoSo, moi, ct);
    }
}
