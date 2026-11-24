using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Infrastructure.Data.MaKhoa;

/// <summary>
/// Quy tắc đặt MÃ KHÓA CHÍNH có ý nghĩa cho từng bảng – một chỗ duy nhất để đọc/sửa.
/// Các đoạn mã cách nhau bằng "-", chữ in hoa không dấu; chỉ dùng thông tin KHÔNG BAO GIỜ THAY ĐỔI của bản ghi
/// (service chặn sửa các thông tin này). Bảng con ghép mã bảng cha nên mã tự kể được bản ghi thuộc về đâu.
/// Số thứ tự lấy từ <see cref="BoDemMa"/> nên không trùng khi tạo đồng thời.
/// </summary>
internal sealed class QuyTacMaKhoaChinh(DbContext db, CancellationToken ct)
{
    /// <summary>Thứ tự sinh mã: bảng cha trước bảng con (mã con ghép mã cha).</summary>
    public static readonly Type[] ThuTu =
    [
        typeof(VaiTro), typeof(ChuongTrinhTiemChung), typeof(NhomBenh), typeof(HangSanXuat), typeof(CoSoYTe),
        typeof(TaiKhoan), typeof(HoSoBenhNhan), typeof(Vaccine), typeof(PhacDoTiem), typeof(LichTiemChuongTrinh),
        typeof(LoVaccine), typeof(KhungGio), typeof(DotTiemChung), typeof(MoiTiem), typeof(PhieuDangKy), typeof(ChiTietPhieuDangKy),
        typeof(ThanhToan), typeof(HoaDon), typeof(KhamSangLoc), typeof(LichSuTiem), typeof(TheoDoiSauTiem),
        typeof(ThongBao), typeof(NhatKyEmail), typeof(CuocTroChuyen), typeof(TinNhan), typeof(KetQuaGoiYLich), typeof(TaiLieuAi),
        typeof(CauHinhAi), typeof(XacThucOtp), typeof(RefreshToken),
    ];

    private static readonly TimeSpan GioVietNam = TimeSpan.FromHours(7);

    public async Task<string> SinhAsync(EntityEntry e) => e.Entity switch
    {
        // ---------- Danh mục: mã viết tắt ----------
        VaiTro x => x.TenVaiTro switch
        {
            VaiTros.QuanTriVien => "QTV",
            VaiTros.LeTanThuNgan => "LT",
            VaiTros.BacSi => "BS",
            VaiTros.DieuDuong => "DD",
            VaiTros.NguoiDan => "ND",
            _ => await DuyNhatAsync(e, VietTat.MaNgan(x.TenVaiTro)),
        },
        ChuongTrinhTiemChung x => await DuyNhatAsync(e, x.LoaiChuongTrinh switch
        {
            LoaiChuongTrinh.Tcmr => "MR",
            LoaiChuongTrinh.DichVu => "DV",
            _ => VietTat.MaNgan(x.TenChuongTrinh),
        }),
        NhomBenh x => await DuyNhatAsync(e, VietTat.MaNgan(x.TenNhomBenh)),         // VGB, BH, SOI, SXH…
        HangSanXuat x => await DuyNhatAsync(e, VietTat.MaHang(x.TenHang)),          // SAN, GSK, MSD, PFI…

        // TT-HC-01: Trung tâm (TT) / Trạm y tế (TYT) – viết tắt phường/xã nơi đặt cơ sở – STT
        CoSoYTe x => await DemAsync(
            $"{(VietTat.KhongDau(x.TenCoSo).StartsWith("TRAM") ? "TYT" : "TT")}-{VietTat.ChuCaiDau(await TenPhuongXaAsync(x))}", 2),

        // ND-00005 (người dân) / NV-00003 (nhân viên, quản trị) – người dân và nhân viên không đổi qua lại được
        TaiKhoan x => await DemAsync(Cha(e, nameof(TaiKhoan.MaVaiTro)) == "ND" ? "ND" : "NV", 5),

        // ND-00005-H02: hồ sơ thứ 2 của tài khoản ND-00005.
        // HS-261114-0003: hồ sơ thứ 3 lễ tân tạo tại quầy ngày 14/11/2026 (chưa có tài khoản; giữ nguyên mã khi liên kết sau này)
        HoSoBenhNhan x => x.MaTaiKhoan is null && x.TaiKhoan is null
            ? await DemAsync($"HS-{Ngay(x.NgayTao)}", 4)
            : await DemAsync($"{Cha(e, nameof(HoSoBenhNhan.MaTaiKhoan))}-H", 2, noi: ""),

        // DV-6T1-SAN-01: chương trình – loại (bệnh phòng) – hãng – STT
        Vaccine => await DemAsync(
            $"{Cha(e, nameof(Vaccine.MaChuongTrinh))}-{LoaiVaccine(e)}-{Cha(e, nameof(Vaccine.MaHang))}", 2),

        // DV-6T1-SAN-01-M3: mũi 3 trong phác đồ / lịch TCMR của vaccine
        PhacDoTiem x => await DuyNhatAsync(e, $"{Cha(e, nameof(PhacDoTiem.MaVaccine))}-M{x.MuiThu}"),
        LichTiemChuongTrinh x => await DuyNhatAsync(e, $"{Cha(e, nameof(LichTiemChuongTrinh.MaVaccine))}-M{x.MuiThu}"),

        // TT-HC-01-DV-6T1-SAN-01-2611-01: lô thứ 1 của vaccine nhập tháng 11/2026 tại cơ sở
        LoVaccine x => await DemAsync(
            $"{Cha(e, nameof(LoVaccine.MaCoSo))}-{Cha(e, nameof(LoVaccine.MaVaccine))}-{x.NgayNhap:yyMM}", 2),

        // TT-HC-01-261105-0730: ca 7h30 ngày 05/11/2026 tại cơ sở
        KhungGio x => await DuyNhatAsync(e, $"{Cha(e, nameof(KhungGio.MaCoSo))}-{x.Ngay:yyMMdd}-{x.GioBatDau:HHmm}"),

        // DOT-TYT-TK-01-2611-01: đợt TCMR thứ 1 bắt đầu tháng 11/2026 tại trạm
        DotTiemChung x => await DemAsync($"DOT-{Cha(e, nameof(DotTiemChung.MaCoSo))}-{x.NgayBatDau:yyMM}", 2),

        // MT-DOT-TYT-TK-01-2611-01-0007: lời mời thứ 7 của đợt
        MoiTiem => await DemAsync($"MT-{Cha(e, nameof(MoiTiem.MaDot))}", 4),

        // PDK-DV-261105-012: phiếu dịch vụ (DV) / tiêm chủng mở rộng (MR) thứ 12 đặt ngày 05/11/2026
        PhieuDangKy x => await DemAsync($"PDK-{(x.MaKhungGio != null || x.KhungGio != null ? "DV" : "MR")}-{Ngay(x.NgayTao)}", 3),

        // PDK-DV-261105-012-DV-6T1-SAN-01: dòng vaccine Hexaxim trong phiếu
        ChiTietPhieuDangKy => await DuyNhatAsync(e,
            $"{Cha(e, nameof(ChiTietPhieuDangKy.MaPhieu))}-{Cha(e, nameof(ChiTietPhieuDangKy.MaVaccine))}"),

        // PDK-DV-261105-012-VNP-1: lần thanh toán thứ 1 qua VNPay của phiếu (TM tiền mặt, CK chuyển khoản, THE thẻ)
        ThanhToan x => await DemAsync($"{Cha(e, nameof(ThanhToan.MaPhieu))}-{MaPhuongThuc(x.PhuongThuc)}", 1),

        // HD-261105-003: hóa đơn thứ 3 lập ngày 05/11/2026
        HoaDon x => await DemAsync($"HD-{Ngay(x.NgayLap)}", 3),

        // PDK-DV-261105-012-KSL-1: lần khám sàng lọc thứ 1 của phiếu
        KhamSangLoc => await DemAsync($"{Cha(e, nameof(KhamSangLoc.MaPhieu))}-KSL", 1),

        // ND-00005-H02-MR-5T1-SII-01-M1: mũi 1 vaccine 5 trong 1 (TCMR) của hồ sơ ND-00005-H02
        LichSuTiem x => await DuyNhatAsync(e,
            $"{Cha(e, nameof(LichSuTiem.MaHoSo))}-{Cha(e, nameof(LichSuTiem.MaVaccine))}-M{x.MuiThu}"),

        // …-M1-TD: phiếu theo dõi sau tiêm của đúng mũi tiêm đó
        TheoDoiSauTiem => await DuyNhatAsync(e, $"{Cha(e, nameof(TheoDoiSauTiem.MaLichSu))}-TD"),

        // TB-NHAC-261105-0015: thông báo nhắc lịch thứ 15 trong ngày
        ThongBao x => await DemAsync($"TB-{MaLoaiThongBao(x.LoaiThongBao)}-{Ngay(x.NgayTao)}", 4),

        // EM-261105-0042: email thứ 42 xếp vào hàng đợi trong ngày
        NhatKyEmail x => await DemAsync($"EM-{Ngay(x.NgayTao)}", 4),

        // CHAT-261105-002 ; tin nhắn CHAT-261105-002-AI-007 (ND người dân, AI, NV nhân viên)
        CuocTroChuyen x => await DemAsync($"CHAT-{Ngay(x.NgayTao)}", 3),
        TinNhan x => await DemAsync(Cha(e, nameof(TinNhan.MaCuocTroChuyen)), 3,
            tienToHienThi: $"{Cha(e, nameof(TinNhan.MaCuocTroChuyen))}-{MaNguoiGui(x.LoaiNguoiGui)}"),

        // ND-00005-H02-GY-261105-01: lần AI gợi ý lịch thứ 1 trong ngày cho hồ sơ
        KetQuaGoiYLich x => await DemAsync($"{Cha(e, nameof(KetQuaGoiYLich.MaHoSo))}-GY-{Ngay(x.NgayTao)}", 2),

        // TL-FAQ-001 (PL pháp luật, YK y khoa, VC thông tin vaccine, FAQ câu hỏi thường gặp)
        TaiLieuAi x => await DemAsync($"TL-{MaLoaiTaiLieu(x.LoaiTaiLieu)}", 3),
        CauHinhAi => await DemAsync("AI", 2),
        XacThucOtp x => await DemAsync($"OTP-{Ngay(x.NgayTao)}", 4),
        RefreshToken x => await DemAsync($"RT-{Ngay(x.NgayTao)}", 6),

        _ => throw new InvalidOperationException($"Chưa có quy tắc mã khóa chính cho bảng {e.Metadata.ClrType.Name}."),
    };

    // ---------- Đoạn mã ----------

    /// <summary>Loại vaccine theo bệnh phòng: 1 bệnh → mã bệnh (VGB, ROTA…); nhiều bệnh → "nT1" (6T1 = 6 trong 1).</summary>
    /// Mã tạm EF giữ trong ChangeTracker (thuộc tính trên đối tượng vẫn null) nên phải so khớp qua Entry().CurrentValue.
    private string LoaiVaccine(EntityEntry vaccine)
    {
        var maVaccine = vaccine.Property(nameof(Vaccine.MaVaccine)).CurrentValue as string;
        var maBenh = db.ChangeTracker.Entries<VaccineNhomBenh>()
            .Where(n => n.State != EntityState.Deleted
                        && (ReferenceEquals(n.Entity.Vaccine, vaccine.Entity)
                            || (maVaccine is not null && n.Property(x => x.MaVaccine).CurrentValue == maVaccine)))
            .Select(n => n.Entity.NhomBenh is { } nb ? Cha(db.Entry(nb), nameof(NhomBenh.MaNhomBenh)) : n.Property(x => x.MaNhomBenh).CurrentValue)
            .Distinct().ToList();
        return maBenh.Count switch { 0 => "KHAC", 1 => maBenh[0], var n => $"{n}T1" };
    }

    /// <summary>Tên phường/xã bỏ chữ "Phường"/"Xã"/"Đặc khu": "Phường Hải Châu" → "Hải Châu".</summary>
    private async Task<string> TenPhuongXaAsync(CoSoYTe coSo)
    {
        var ten = coSo.PhuongXa?.TenPhuongXa
                  ?? (await db.Set<PhuongXa>().FindAsync([coSo.MaPhuongXa], ct))?.TenPhuongXa
                  ?? throw new InvalidOperationException($"Không tìm thấy phường/xã '{coSo.MaPhuongXa}'.");
        foreach (var loai in new[] { "Phường ", "Xã ", "Đặc khu " })
            if (ten.StartsWith(loai, StringComparison.OrdinalIgnoreCase)) return ten[loai.Length..];
        return ten;
    }

    private static string MaPhuongThuc(string phuongThuc) => phuongThuc switch
    {
        PhuongThucThanhToan.VnPay => "VNP",
        PhuongThucThanhToan.TienMat => "TM",
        PhuongThucThanhToan.ChuyenKhoan => "CK",
        PhuongThucThanhToan.The => "THE",
        _ => VietTat.MaNgan(phuongThuc),
    };

    private static string MaLoaiThongBao(string loai) => loai switch
    {
        LoaiThongBao.NhacLichTiem => "NHAC",
        LoaiThongBao.MoiTiemTcmr => "MOI",
        LoaiThongBao.KetQuaDuyet => "DUYET",
        LoaiThongBao.DanDoSauTiem => "DANDO",
        LoaiThongBao.PhieuMoi => "PHIEU",
        LoaiThongBao.YeuCauHoTroChat => "HOTRO",
        _ => "HT",
    };

    private static string MaNguoiGui(string loai) => loai switch
    {
        LoaiNguoiGui.Ai => "AI",
        LoaiNguoiGui.NhanVien => "NV",
        _ => "ND",
    };

    private static string MaLoaiTaiLieu(string loai) => loai switch
    {
        "VAN_BAN_PHAP_LUAT" => "PL",
        "HUONG_DAN_Y_KHOA" => "YK",
        "THONG_TIN_VACCINE" => "VC",
        "CAU_HOI_THUONG_GAP" => "FAQ",
        _ => VietTat.MaNgan(loai),
    };

    /// <summary>yyMMdd theo giờ Việt Nam.</summary>
    private static string Ngay(DateTime utc) => (utc + GioVietNam).ToString("yyMMdd");

    // ---------- Hỗ trợ ----------

    /// <summary>Mã bảng cha qua khóa ngoại (cha luôn được sinh mã trước – xem <see cref="ThuTu"/>).</summary>
    private string Cha(EntityEntry e, string khoaNgoai)
    {
        var giaTri = e.Property(khoaNgoai).CurrentValue as string;
        if (giaTri is not null && !MaTam.La(giaTri)) return giaTri;

        // Khóa ngoại chưa được cập nhật theo mã mới của cha: tìm cha qua điều hướng
        var dieuHuong = e.Navigations.FirstOrDefault(n =>
            n.Metadata is Microsoft.EntityFrameworkCore.Metadata.INavigation nav
            && nav.ForeignKey.Properties.Any(p => p.Name == khoaNgoai) && !nav.IsCollection);
        if (dieuHuong?.CurrentValue is { } cha)
            return (string)db.Entry(cha).Property(db.Entry(cha).Metadata.FindPrimaryKey()!.Properties[0].Name).CurrentValue!;
        throw new InvalidOperationException($"Không xác định được mã cha '{khoaNgoai}' của {e.Metadata.ClrType.Name}.");
    }

    /// <summary>Tiền tố + số thứ tự đủ chữ số: DemAsync("PDK-DV-261105", 3) → "PDK-DV-261105-013".</summary>
    private async Task<string> DemAsync(string tienTo, int soChuSo, string noi = "-", string? tienToHienThi = null)
    {
        var so = await BoDemMa.TiepTheoAsync(db, tienTo, ct);
        return $"{tienToHienThi ?? tienTo}{(tienToHienThi is null ? noi : "-")}{so.ToString(new string('0', soChuSo))}";
    }

    /// <summary>Mã không có số thứ tự; nếu (hiếm khi) đã có bản ghi trùng mã thì thêm "-2", "-3"…</summary>
    private async Task<string> DuyNhatAsync(EntityEntry e, string ma)
    {
        var daCo = await db.FindAsync(e.Metadata.ClrType, [ma], ct);
        if (daCo is null || ReferenceEquals(daCo, e.Entity)) return ma;
        return $"{ma}-{await BoDemMa.TiepTheoAsync(db, ma, ct) + 1}";
    }
}
