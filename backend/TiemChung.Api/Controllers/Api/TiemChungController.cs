using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.DieuDuong)]
[Route("api/tiem-chung")]
public class TiemChungController(ITiemChungService tiemChungService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<PhieuTaiCoSoResponse>>> HangCho([FromQuery] string? filter, CancellationToken ct) =>
        ApiResponse<List<PhieuTaiCoSoResponse>>.Ok(await tiemChungService.HangChoAsync(filter, ct));

    [HttpGet("{maPhieu:guid}")]
    public async Task<ApiResponse<PhieuTiemResponse>> Lay(Guid maPhieu, CancellationToken ct) =>
        ApiResponse<PhieuTiemResponse>.Ok(await tiemChungService.LayAsync(maPhieu, ct));

    [HttpPost("chi-tiet/{maChiTiet:guid}/tiem")]
    public async Task<ApiResponse<Guid>> Tiem(Guid maChiTiet, TiemMuiRequest request, CancellationToken ct) =>
        ApiResponse<Guid>.Ok(await tiemChungService.TiemAsync(maChiTiet, request, ct), "Đã ghi nhận mũi tiêm, bắt đầu theo dõi sau tiêm");

    [HttpPost("chi-tiet/{maChiTiet:guid}/huy")]
    public async Task<ApiResponse<bool>> HuyMui(Guid maChiTiet, CancellationToken ct)
    {
        await tiemChungService.HuyMuiAsync(maChiTiet, ct);
        return ApiResponse<bool>.Ok(true, "Đã ghi nhận không tiêm mũi này");
    }

    [HttpGet("theo-doi")]
    public async Task<ApiResponse<List<TheoDoiResponse>>> DangTheoDoi(CancellationToken ct) =>
        ApiResponse<List<TheoDoiResponse>>.Ok(await tiemChungService.DangTheoDoiAsync(ct));

    [HttpPost("theo-doi/{maTheoDoi:guid}/ket-thuc")]
    public async Task<ApiResponse<bool>> KetThucTheoDoi(Guid maTheoDoi, KetThucTheoDoiRequest request, CancellationToken ct)
    {
        await tiemChungService.KetThucTheoDoiAsync(maTheoDoi, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã kết thúc theo dõi sau tiêm");
    }
}
