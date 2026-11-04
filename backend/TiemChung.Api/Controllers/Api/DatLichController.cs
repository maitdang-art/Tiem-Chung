using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.NguoiDan)]
[Route("api/dat-lich")]
public class DatLichController(IDatLichService datLichService) : ControllerBase
{
    [HttpGet("co-so")]
    public async Task<ApiResponse<List<CoSoDatLichResponse>>> LayCoSo(CancellationToken ct) =>
        ApiResponse<List<CoSoDatLichResponse>>.Ok(await datLichService.LayCoSoConChoAsync(ct));

    [HttpGet("co-so/{maCoSo:guid}/khung-gio")]
    public async Task<ApiResponse<List<KhungGioTrongResponse>>> LayKhungGio(
        Guid maCoSo, [FromQuery] KhungGioTrongQuery query, CancellationToken ct) =>
        ApiResponse<List<KhungGioTrongResponse>>.Ok(await datLichService.LayKhungGioAsync(maCoSo, query, ct));

    [HttpPost]
    public async Task<ApiResponse<DatLichResponse>> DatLich(DatLichRequest request, CancellationToken ct) =>
        ApiResponse<DatLichResponse>.Ok(await datLichService.DatLichAsync(request, ct), "Đặt lịch thành công, phiếu đang chờ duyệt");
}
