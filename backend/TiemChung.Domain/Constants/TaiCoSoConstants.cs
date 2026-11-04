namespace TiemChung.Domain.Constants;

// Hằng dùng riêng cho quy trình tiêm tại cơ sở y tế (Nghị định 104/2016/NĐ-CP):
// tiếp nhận → khám sàng lọc → tiêm → theo dõi sau tiêm.

public static class QuyTrinhTaiCoSo
{
    /// <summary>Thời gian theo dõi tối thiểu tại cơ sở sau khi tiêm.</summary>
    public const int SoPhutTheoDoiToiThieu = 30;

    /// <summary>Thân nhiệt từ mức này trở lên được coi là sốt – mặc định phải tạm hoãn tiêm.</summary>
    public const decimal NhietDoSot = 37.5m;

    /// <summary>Quyết định của bác sĩ cho từng mũi trong phiếu.</summary>
    public static readonly string[] QuyetDinhKham =
        [TrangThaiChiTiet.DuocChiDinh, TrangThaiChiTiet.TamHoan, TrangThaiChiTiet.ChongChiDinh];

    /// <summary>Mũi đã có kết cục cuối cùng; phiếu hoàn thành khi mọi mũi ở một trong các trạng thái này.</summary>
    public static readonly string[] ChiTietDaXong =
        [TrangThaiChiTiet.DaTiem, TrangThaiChiTiet.TamHoan, TrangThaiChiTiet.ChongChiDinh, TrangThaiChiTiet.DaHuy];

    /// <summary>Mũi không phải trả tiền (bác sĩ không chỉ định hoặc đã hủy).</summary>
    public static readonly string[] ChiTietKhongTinhTien =
        [TrangThaiChiTiet.TamHoan, TrangThaiChiTiet.ChongChiDinh, TrangThaiChiTiet.DaHuy];

    /// <summary>Phiếu dịch vụ còn được thu tiền tại quầy.</summary>
    public static readonly string[] PhieuDuocThuTien =
        [TrangThaiPhieu.ChoDuyet, TrangThaiPhieu.DaDuyet, TrangThaiPhieu.ChoKham, TrangThaiPhieu.ChoTiem];
}

/// <summary>TheoDoiSauTiem.ketLuan.</summary>
public static class KetLuanTheoDoi
{
    /// <summary>Giá trị khi vừa tiêm xong, đang trong thời gian theo dõi.</summary>
    public const string DangTheoDoi = "DANG_THEO_DOI";
    public const string BinhThuong = "BINH_THUONG";
    public const string OnDinhSauXuLy = "ON_DINH_SAU_XU_LY";
    public const string ChuyenVien = "CHUYEN_VIEN";
}

/// <summary>Cách tính tiền trên hóa đơn – giá vaccine đã gồm thuế GTGT.</summary>
public static class ThueHoaDon
{
    /// <summary>Thuế suất GTGT mặc định của vaccine (%).</summary>
    public const decimal ThueSuatMacDinh = 5m;

    /// <summary>Tách tiền trước thuế và tiền thuế từ tổng tiền đã gồm thuế (làm tròn đến đồng).</summary>
    public static (decimal TruocThue, decimal TienThue) TachThue(decimal tongDaGomThue, decimal thueSuat)
    {
        var truocThue = Math.Round(tongDaGomThue * 100 / (100 + thueSuat), 0, MidpointRounding.AwayFromZero);
        return (truocThue, tongDaGomThue - truocThue);
    }
}
