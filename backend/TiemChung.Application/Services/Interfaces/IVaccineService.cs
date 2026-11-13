using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Vaccine.Requests;
using TiemChung.Application.Dtos.Vaccine.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Danh mục vaccine: tra cứu công khai và quản trị (thêm/sửa, phác đồ, nhóm bệnh, ảnh).</summary>
public interface IVaccineService
{
    /// <summary>Tìm kiếm công khai – chỉ vaccine đang hoạt động.</summary>
    Task<BasePaginationResponse<VaccineTomTatResponse>> TimKiemAsync(VaccineQuery query, CancellationToken ct = default);

    /// <summary>Chi tiết công khai – vaccine đã ngừng trả 404.</summary>
    Task<VaccineChiTietResponse> LayChiTietAsync(string maVaccine, CancellationToken ct = default);

    Task<BasePaginationResponse<VaccineTomTatResponse>> LayDanhSachQuanTriAsync(QuanTriVaccineQuery query, CancellationToken ct = default);
    Task<VaccineChiTietResponse> LayChiTietQuanTriAsync(string maVaccine, CancellationToken ct = default);
    Task<string> TaoAsync(LuuVaccineRequest request, CancellationToken ct = default);

    /// <summary>Cập nhật thông tin; nhóm bệnh và phác đồ được thay toàn bộ, số mũi = số dòng phác đồ.</summary>
    Task CapNhatAsync(string maVaccine, LuuVaccineRequest request, CancellationToken ct = default);

    Task DoiTrangThaiAsync(string maVaccine, bool trangThai, CancellationToken ct = default);

    /// <summary>Chỉ xóa được vaccine chưa từng được dùng (phiếu, lô, lịch sử tiêm…); còn lại báo 409 – hãy ngừng thay vì xóa.</summary>
    Task XoaAsync(string maVaccine, CancellationToken ct = default);

    /// <summary>Lưu ảnh minh họa (jpg/png/webp, tối đa 2MB), xóa ảnh cũ; trả về đường dẫn ảnh mới.</summary>
    Task<string> CapNhatHinhAnhAsync(string maVaccine, string tenTep, long kichThuoc, Stream noiDung, CancellationToken ct = default);
}
