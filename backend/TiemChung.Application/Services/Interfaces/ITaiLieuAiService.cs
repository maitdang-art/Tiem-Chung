using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.QuanTriAi.Requests;
using TiemChung.Application.Dtos.QuanTriAi.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Quản trị kho tri thức AI (TaiLieuAi). Nội dung nằm trong tệp lưu bằng IFileStorage.</summary>
public interface ITaiLieuAiService
{
    Task<BasePaginationResponse<TaiLieuAiResponse>> LayDanhSachAsync(TaiLieuAiQuery query, CancellationToken ct = default);

    /// <summary>Tải lên tệp văn bản UTF-8 (.txt, .md) tối đa 2 MB.</summary>
    Task<string> TaoAsync(TaoTaiLieuAiRequest request, string tenTep, Stream noiDung, CancellationToken ct = default);

    Task DoiTrangThaiAsync(string maTaiLieu, bool trangThai, CancellationToken ct = default);
    Task XoaAsync(string maTaiLieu, CancellationToken ct = default);

    /// <summary>Nạp các tài liệu mẫu đóng gói sẵn (bỏ qua tài liệu đã có cùng tên). Trả về số tài liệu được thêm.</summary>
    Task<int> NapTaiLieuMauAsync(CancellationToken ct = default);

    /// <summary>Nạp tài liệu mẫu nhân danh một tài khoản (dùng khi khởi tạo hệ thống, chưa có người đăng nhập).</summary>
    Task<int> NapTaiLieuMauAsync(string maNguoiTao, CancellationToken ct = default);

    /// <summary>Thử truy vấn kho tri thức – xem AI sẽ nhận được những đoạn nào.</summary>
    Task<List<DoanTriThuc>> TimThuAsync(string cauHoi, CancellationToken ct = default);
}
