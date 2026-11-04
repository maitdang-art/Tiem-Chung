using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.KhoVaccine.Requests;
using TiemChung.Application.Dtos.KhoVaccine.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.QuanTriVien)]
[Route("api/quan-tri/kho-vaccine")]
public class QuanTriKhoVaccineController(IQuanLyKhoService khoService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<LoVaccineResponse>>> DanhSach(
        [FromQuery] KhoVaccineQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<LoVaccineResponse>>.Ok(await khoService.LayDanhSachAsync(query, ct));

    [HttpGet("canh-bao")]
    public async Task<ApiResponse<CanhBaoKhoResponse>> CanhBao([FromQuery] Guid? maCoSo, CancellationToken ct) =>
        ApiResponse<CanhBaoKhoResponse>.Ok(await khoService.LayCanhBaoAsync(maCoSo, ct));

    [HttpPost]
    public async Task<ApiResponse<Guid>> NhapLo(NhapLoRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await khoService.NhapLoAsync(request, ct), "Đã nhập lô vaccine");

    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<bool>> CapNhat(Guid id, CapNhatLoRequest request, CancellationToken ct)
    {
        await khoService.CapNhatAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã cập nhật lô vaccine");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Xoa(Guid id, CancellationToken ct)
    {
        await khoService.XoaAsync(id, ct);
        return ApiResponse<bool>.Ok(true, "Đã xóa lô vaccine");
    }
}
