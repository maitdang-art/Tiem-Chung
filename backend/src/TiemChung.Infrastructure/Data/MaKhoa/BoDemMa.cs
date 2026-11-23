using Microsoft.EntityFrameworkCore;

namespace TiemChung.Infrastructure.Data.MaKhoa;

/// <summary>
/// Bảng kỹ thuật (không thuộc ERD nghiệp vụ): giữ số thứ tự cuối cùng đã cấp cho mỗi tiền tố mã,
/// ví dụ tiền tố "PDK-DV-261105" → 12 nghĩa là phiếu tiếp theo trong ngày là số 013.
/// </summary>
public class BoDemMa
{
    public string TienTo { get; set; } = null!;
    public int GiaTri { get; set; }

    internal static void CauHinh(ModelBuilder mb) => mb.Entity<BoDemMa>(b =>
    {
        b.ToTable("BoDemMa");
        b.HasKey(x => x.TienTo);
        b.Property(x => x.TienTo).HasColumnName("tienTo").HasMaxLength(100);
        b.Property(x => x.GiaTri).HasColumnName("giaTri");
    });

    /// <summary>
    /// Lấy số tiếp theo của một tiền tố bằng MỘT câu lệnh nguyên tử của PostgreSQL (INSERT … ON CONFLICT DO UPDATE … RETURNING):
    /// hai yêu cầu đồng thời luôn nhận hai số khác nhau. Chạy trong transaction hiện tại (nếu có) của DbContext.
    /// </summary>
    public static async Task<int> TiepTheoAsync(DbContext db, string tienTo, CancellationToken ct)
    {
        var ketQua = await db.Database.SqlQuery<int>($"""
            INSERT INTO "BoDemMa" ("tienTo", "giaTri") VALUES ({tienTo}, 1)
            ON CONFLICT ("tienTo") DO UPDATE SET "giaTri" = "BoDemMa"."giaTri" + 1
            RETURNING "giaTri" AS "Value"
            """).ToListAsync(ct);
        return ketQua[0];
    }
}
