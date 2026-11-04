using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.Vaccine.Requests;
using TiemChung.Application.Dtos.Vaccine.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/vaccine")]
public class QuanTriVaccineController(IVaccineService vaccineService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<VaccineTomTatResponse>>> DanhSach(
        [FromQuery] QuanTriVaccineQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<VaccineTomTatResponse>>.Ok(await vaccineService.LayDanhSachQuanTriAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<VaccineChiTietResponse>> ChiTiet(Guid id, CancellationToken ct) =>
        ApiResponse<VaccineChiTietResponse>.Ok(await vaccineService.LayChiTietQuanTriAsync(id, ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> Tao(LuuVaccineRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await vaccineService.TaoAsync(request, ct), "Đã thêm vaccine");

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, LuuVaccineRequest request, CancellationToken ct)
    {
        await vaccineService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật vaccine");
    }

    [HttpPut("{id:guid}/trang-thai")]
    public async Task<ApiResponse<bool>> DoiTrangThai(Guid id, DoiTrangThaiRequest request, CancellationToken ct)
    {
        await vaccineService.DoiTrangThaiAsync(id, request.TrangThai, ct);
        return ApiResponse<bool>.Ok(true, request.TrangThai ? "Đã mở cung cấp vaccine" : "Đã ngừng cung cấp vaccine");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await vaccineService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa vaccine");
    }

    [HttpPost("{id:guid}/hinh-anh")]
    [RequestSizeLimit(AnhVaccine.DungLuongToiDa + 64 * 1024)]
    public async Task<ApiResponse<string>> TaiAnh(Guid id, IFormFile tep, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        var duongDan = await vaccineService.CapNhatHinhAnhAsync(id, tep.FileName, tep.Length, noiDung, ct);
        return ApiResponse<string>.Ok(duongDan, "Đã cập nhật ảnh vaccine");
    }
}
