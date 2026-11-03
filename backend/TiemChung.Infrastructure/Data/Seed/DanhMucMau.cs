namespace TiemChung.Infrastructure.Data.Seed;

/// <summary>
/// Danh mục vaccine mẫu. Tên, hãng, độ tuổi theo thông tin công khai; giá dịch vụ chỉ mang tính tham khảo
/// để chạy thử (không phải bảng giá chính thức của cơ sở nào).
/// </summary>
internal static class DanhMucMau
{
    public record Hang(string Ten, string QuocGia);

    public record Mui(int MuiThu, int KhoangCachNgay, int? TuoiToiThieuThang, string? GhiChu = null);

    public record VaccineMau(
        string Ten, string Hang, bool Tcmr, decimal Gia, int? TuoiTuThang, int? TuoiDenThang,
        string[] Benh, Mui[] PhacDo, string MoTa, string? ChongChiDinh = null, string? NguonGoc = null);

    /// <summary>Lịch TCMR quốc gia: vaccine – mũi – tháng tuổi.</summary>
    public record LichTcmr(string Vaccine, int MuiThu, int TuoiThang, string? GhiChu = null);

    public static readonly Hang[] HangSanXuat =
    [
        new("Sanofi Pasteur", "Pháp"), new("GSK", "Bỉ"), new("MSD", "Mỹ"), new("Pfizer", "Mỹ"),
        new("Takeda", "Nhật Bản"), new("IVAC", "Việt Nam"), new("VABIOTECH", "Việt Nam"), new("POLYVAC", "Việt Nam"),
        new("Serum Institute of India", "Ấn Độ"),
    ];

    public static readonly (string Ten, string MoTa)[] NhomBenh =
    [
        ("Lao", "Bệnh truyền nhiễm do vi khuẩn lao, trẻ nhỏ dễ mắc lao màng não, lao kê."),
        ("Viêm gan B", "Lây qua máu, mẹ sang con; dễ chuyển thành viêm gan mạn, xơ gan, ung thư gan."),
        ("Bạch hầu", "Nhiễm khuẩn cấp đường hô hấp, có thể gây tắc thở, viêm cơ tim."),
        ("Ho gà", "Ho kéo dài thành cơn, nguy hiểm nhất ở trẻ dưới 6 tháng."),
        ("Uốn ván", "Do vi khuẩn xâm nhập qua vết thương; uốn ván sơ sinh có tỷ lệ tử vong cao."),
        ("Bại liệt", "Do virus bại liệt, có thể gây liệt vĩnh viễn."),
        ("Hib", "Haemophilus influenzae týp b – gây viêm phổi, viêm màng não mủ ở trẻ nhỏ."),
        ("Sởi", "Lây rất mạnh qua đường hô hấp, biến chứng viêm phổi, viêm não."),
        ("Rubella", "Nguy hiểm với phụ nữ mang thai – gây dị tật bẩm sinh cho thai nhi."),
        ("Quai bị", "Viêm tuyến mang tai, có thể gây viêm tinh hoàn, viêm màng não."),
        ("Viêm não Nhật Bản", "Lây qua muỗi, tỷ lệ tử vong và di chứng thần kinh cao."),
        ("Tiêu chảy do Rota", "Nguyên nhân hàng đầu gây tiêu chảy cấp, mất nước ở trẻ dưới 5 tuổi."),
        ("Phế cầu", "Gây viêm phổi, viêm tai giữa, viêm màng não, nhiễm khuẩn huyết."),
        ("Thủy đậu", "Phát ban mụn nước, có thể biến chứng nhiễm trùng da, viêm phổi."),
        ("Cúm", "Bệnh hô hấp cấp tính, cần tiêm nhắc hằng năm."),
        ("HPV", "Virus gây ung thư cổ tử cung và một số bệnh lý sinh dục."),
        ("Viêm gan A", "Lây qua đường tiêu hóa (thức ăn, nước uống)."),
        ("Não mô cầu", "Gây viêm màng não, nhiễm khuẩn huyết tiến triển rất nhanh."),
        ("Dại", "Gần như tử vong 100% khi đã lên cơn; cần tiêm ngay sau phơi nhiễm."),
        ("Thương hàn", "Nhiễm khuẩn đường tiêu hóa do Salmonella Typhi."),
        ("Sốt xuất huyết", "Lây qua muỗi vằn, có thể gây sốc, xuất huyết nặng."),
    ];

    private static readonly Mui[] MotMui = [new(1, 0, null)];

    public static readonly VaccineMau[] Vaccine =
    [
        // ---------- Tiêm chủng mở rộng (miễn phí) ----------
        new("Viêm gan B sơ sinh (Gene-HBvax)", "VABIOTECH", true, 0, 0, 1, ["Viêm gan B"], MotMui,
            "Tiêm cho trẻ sơ sinh trong vòng 24 giờ sau sinh.", NguonGoc: "Việt Nam"),
        new("BCG (phòng Lao)", "IVAC", true, 0, 0, 12, ["Lao"], MotMui,
            "Tiêm trong da một lần cho trẻ trong tháng đầu sau sinh.", "Trẻ nhiễm HIV có triệu chứng, suy giảm miễn dịch.", "Việt Nam"),
        new("Vắc xin 5 trong 1 DPT-VGB-Hib (TCMR)", "Serum Institute of India", true, 0, 2, 12,
            ["Bạch hầu", "Ho gà", "Uốn ván", "Viêm gan B", "Hib"],
            [new(1, 0, 2), new(2, 30, 3), new(3, 30, 4)], "Tiêm 3 mũi lúc 2, 3, 4 tháng tuổi, các mũi cách nhau tối thiểu 1 tháng.",
            "Phản ứng nặng sau mũi tiêm trước.", "Ấn Độ"),
        new("Vắc xin bại liệt uống bOPV", "POLYVAC", true, 0, 2, 60, ["Bại liệt"],
            [new(1, 0, 2), new(2, 30, 3), new(3, 30, 4)], "Uống 2 giọt mỗi lần lúc 2, 3, 4 tháng tuổi.", NguonGoc: "Việt Nam"),
        new("Vắc xin bại liệt tiêm IPV", "Sanofi Pasteur", true, 0, 5, 60, ["Bại liệt"],
            [new(1, 0, 5), new(2, 120, 9)], "Tiêm 2 mũi lúc 5 và 9 tháng tuổi.", NguonGoc: "Pháp"),
        new("Vắc xin Sởi (MVVAC)", "POLYVAC", true, 0, 9, 24, ["Sởi"], [new(1, 0, 9)],
            "Tiêm 1 mũi lúc 9 tháng tuổi.", "Phụ nữ có thai, suy giảm miễn dịch.", "Việt Nam"),
        new("Vắc xin Sởi – Rubella (MRVAC)", "POLYVAC", true, 0, 18, 60, ["Sởi", "Rubella"], [new(1, 0, 18)],
            "Tiêm 1 mũi lúc 18 tháng tuổi.", "Phụ nữ có thai, suy giảm miễn dịch.", "Việt Nam"),
        new("Vắc xin DPT nhắc lại", "IVAC", true, 0, 18, 72, ["Bạch hầu", "Ho gà", "Uốn ván"], [new(1, 0, 18)],
            "Mũi nhắc lúc 18 tháng tuổi.", NguonGoc: "Việt Nam"),
        new("Viêm não Nhật Bản (Jevax)", "VABIOTECH", true, 0, 12, 180, ["Viêm não Nhật Bản"],
            [new(1, 0, 12), new(2, 7, 12, "Sau mũi 1 từ 1–2 tuần"), new(3, 365, 24, "Sau mũi 2 một năm")],
            "Tiêm 3 mũi: 2 mũi đầu lúc 12 tháng (cách 1–2 tuần), mũi 3 sau 1 năm.", NguonGoc: "Việt Nam"),
        new("Uốn ván hấp phụ (VAT) cho phụ nữ có thai", "IVAC", true, 0, 180, null, ["Uốn ván"],
            [new(1, 0, null), new(2, 30, null, "Cách mũi 1 ít nhất 1 tháng")],
            "Tiêm cho phụ nữ có thai để phòng uốn ván sơ sinh.", NguonGoc: "Việt Nam"),

        // ---------- Dịch vụ (có phí) ----------
        new("Hexaxim (6 trong 1)", "Sanofi Pasteur", false, 1_098_000, 2, 24,
            ["Bạch hầu", "Ho gà", "Uốn ván", "Bại liệt", "Hib", "Viêm gan B"],
            [new(1, 0, 2), new(2, 30, 3), new(3, 30, 4), new(4, 365, 16, "Mũi nhắc")],
            "Vắc xin phối hợp 6 trong 1, phác đồ 3 mũi cơ bản và 1 mũi nhắc.", "Phản ứng nặng sau mũi trước; bệnh não không rõ nguyên nhân.", "Pháp"),
        new("Infanrix Hexa (6 trong 1)", "GSK", false, 1_015_000, 2, 24,
            ["Bạch hầu", "Ho gà", "Uốn ván", "Bại liệt", "Hib", "Viêm gan B"],
            [new(1, 0, 2), new(2, 30, 3), new(3, 30, 4), new(4, 365, 16, "Mũi nhắc")],
            "Vắc xin phối hợp 6 trong 1 của GSK.", "Phản ứng nặng sau mũi trước.", "Bỉ"),
        new("Rotateq (uống)", "MSD", false, 665_000, 2, 8, ["Tiêu chảy do Rota"],
            [new(1, 0, 2), new(2, 28, 3), new(3, 28, 4)], "Vắc xin uống 3 liều, liều cuối trước 32 tuần tuổi.",
            "Tiền sử lồng ruột, dị tật đường tiêu hóa chưa điều trị.", "Mỹ"),
        new("Rotarix (uống)", "GSK", false, 825_000, 2, 6, ["Tiêu chảy do Rota"],
            [new(1, 0, 2), new(2, 28, 3)], "Vắc xin uống 2 liều, hoàn tất trước 24 tuần tuổi.", "Tiền sử lồng ruột.", "Bỉ"),
        new("Prevenar 13 (phế cầu)", "Pfizer", false, 1_290_000, 2, null, ["Phế cầu"],
            [new(1, 0, 2), new(2, 30, 3), new(3, 30, 4), new(4, 180, 12, "Mũi nhắc")],
            "Phòng 13 chủng phế cầu, dùng cho trẻ từ 6 tuần tuổi và người lớn.", NguonGoc: "Mỹ"),
        new("Synflorix (phế cầu)", "GSK", false, 1_045_000, 2, 60, ["Phế cầu"],
            [new(1, 0, 2), new(2, 30, 3), new(3, 30, 4), new(4, 180, 12, "Mũi nhắc")], "Phòng 10 chủng phế cầu cho trẻ nhỏ.", NguonGoc: "Bỉ"),
        new("Varivax (thủy đậu)", "MSD", false, 1_085_000, 12, null, ["Thủy đậu"],
            [new(1, 0, 12), new(2, 90, 15)], "Tiêm 2 mũi cho trẻ từ 12 tháng tuổi và người lớn.", "Phụ nữ có thai, suy giảm miễn dịch.", "Mỹ"),
        new("MMR II (sởi – quai bị – rubella)", "MSD", false, 445_000, 12, null, ["Sởi", "Quai bị", "Rubella"],
            [new(1, 0, 12), new(2, 30, 13)], "Phòng 3 bệnh sởi, quai bị, rubella.", "Phụ nữ có thai; tránh mang thai 3 tháng sau tiêm.", "Mỹ"),
        new("Vaxigrip Tetra (cúm 4 chủng)", "Sanofi Pasteur", false, 356_000, 6, null, ["Cúm"],
            [new(1, 0, 6), new(2, 365, 18, "Nhắc lại hằng năm")], "Tiêm nhắc hằng năm; trẻ dưới 9 tuổi tiêm lần đầu cần 2 mũi cách 1 tháng.", NguonGoc: "Pháp"),
        new("Gardasil 9 (HPV)", "MSD", false, 2_950_000, 108, 540, ["HPV"],
            [new(1, 0, 108), new(2, 60, null), new(3, 120, null)], "Phòng 9 týp HPV cho nữ và nam 9–45 tuổi.", "Phụ nữ đang mang thai.", "Mỹ"),
        new("Havax (viêm gan A)", "VABIOTECH", false, 235_000, 24, 216, ["Viêm gan A"],
            [new(1, 0, 24), new(2, 180, null)], "Tiêm 2 mũi cách nhau 6–12 tháng.", NguonGoc: "Việt Nam"),
        new("Imojev (viêm não Nhật Bản)", "Sanofi Pasteur", false, 970_000, 9, null, ["Viêm não Nhật Bản"],
            [new(1, 0, 9), new(2, 365, 21)], "Vắc xin sống giảm độc lực, 2 mũi cho trẻ.", "Phụ nữ có thai, suy giảm miễn dịch.", "Thái Lan"),
        new("Menactra (não mô cầu ACYW)", "Sanofi Pasteur", false, 1_350_000, 9, 660, ["Não mô cầu"],
            [new(1, 0, 9), new(2, 90, 12)], "Phòng não mô cầu nhóm A, C, Y, W-135.", NguonGoc: "Mỹ"),
        new("Verorab (dại)", "Sanofi Pasteur", false, 395_000, 0, null, ["Dại"],
            [new(1, 0, null), new(2, 3, null), new(3, 4, null), new(4, 7, null)],
            "Tiêm phòng trước hoặc sau phơi nhiễm (chó, mèo cắn).", NguonGoc: "Pháp"),
        new("Qdenga (sốt xuất huyết)", "Takeda", false, 1_390_000, 48, null, ["Sốt xuất huyết"],
            [new(1, 0, 48), new(2, 90, null)], "Tiêm 2 mũi cách nhau 3 tháng cho người từ 4 tuổi.", "Phụ nữ có thai, suy giảm miễn dịch.", "Đức"),
        new("Typhim Vi (thương hàn)", "Sanofi Pasteur", false, 305_000, 24, null, ["Thương hàn"], MotMui,
            "Tiêm 1 mũi, nhắc lại sau 3 năm nếu còn nguy cơ.", NguonGoc: "Pháp"),
        new("Engerix-B người lớn (viêm gan B)", "GSK", false, 225_000, 216, null, ["Viêm gan B"],
            [new(1, 0, 216), new(2, 30, null), new(3, 150, null)], "Phác đồ 0 – 1 – 6 tháng cho người lớn.", NguonGoc: "Bỉ"),
    ];

    public static readonly LichTcmr[] LichTiemChuongTrinh =
    [
        new("Viêm gan B sơ sinh (Gene-HBvax)", 1, 0, "Trong vòng 24 giờ sau sinh"),
        new("BCG (phòng Lao)", 1, 0, "Trong tháng đầu sau sinh"),
        new("Vắc xin 5 trong 1 DPT-VGB-Hib (TCMR)", 1, 2),
        new("Vắc xin 5 trong 1 DPT-VGB-Hib (TCMR)", 2, 3, "Cách mũi 1 ít nhất 1 tháng"),
        new("Vắc xin 5 trong 1 DPT-VGB-Hib (TCMR)", 3, 4, "Cách mũi 2 ít nhất 1 tháng"),
        new("Vắc xin bại liệt uống bOPV", 1, 2),
        new("Vắc xin bại liệt uống bOPV", 2, 3),
        new("Vắc xin bại liệt uống bOPV", 3, 4),
        new("Vắc xin bại liệt tiêm IPV", 1, 5),
        new("Vắc xin bại liệt tiêm IPV", 2, 9),
        new("Vắc xin Sởi (MVVAC)", 1, 9),
        new("Viêm não Nhật Bản (Jevax)", 1, 12),
        new("Viêm não Nhật Bản (Jevax)", 2, 12, "Sau mũi 1 từ 1–2 tuần"),
        new("Viêm não Nhật Bản (Jevax)", 3, 24, "Sau mũi 2 một năm"),
        new("Vắc xin Sởi – Rubella (MRVAC)", 1, 18),
        new("Vắc xin DPT nhắc lại", 1, 18),
    ];
}
