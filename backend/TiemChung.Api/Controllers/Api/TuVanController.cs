using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Dtos.TroChuyen.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Bàn tư vấn trực tuyến của nhân viên (lễ tân; quản trị viên được xem/đóng).</summary>
[ApiController]
[Authorize(Roles = VaiTros.LeTanThuNgan + "," + VaiTros.QuanTriVien)]
[Route("api/tu-van")]
public class TuVanController(IHoTroTuVanService hoTroTuVanService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<BasePaginationResponse<CuocTroChuyenResponse>>> LayDanhSach(
        [FromQuery] CuocTroChuyenQuery query, CancellationToken ct) =>
        ApiResponse<BasePaginationResponse<CuocTroChuyenResponse>>.Ok(await hoTroTuVanService.LayDanhSachAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<ChiTietCuocTroChuyenResponse>> Lay(Guid id, CancellationToken ct) =>
        ApiResponse<ChiTietCuocTroChuyenResponse>.Ok(await hoTroTuVanService.LayAsync(id, ct));

    [HttpPost("{id:guid}/tiep-nhan")]
    public async Task<ApiResponse<CuocTroChuyenResponse>> TiepNhan(Guid id, CancellationToken ct) =>
        ApiResponse<CuocTroChuyenResponse>.Ok(await hoTroTuVanService.TiepNhanAsync(id, ct), "Đã tiếp nhận yêu cầu tư vấn");

    [HttpPost("{id:guid}/tin-nhan")]
    public async Task<ApiResponse<TinNhanResponse>> GuiTinNhan(Guid id, GuiTinNhanRequest request, CancellationToken ct) =>
        ApiResponse<TinNhanResponse>.Ok(await hoTroTuVanService.GuiTinNhanAsync(id, request, ct));

    [HttpPost("{id:guid}/dong")]
    public async Task<ApiResponse<CuocTroChuyenResponse>> Dong(Guid id, CancellationToken ct) =>
        ApiResponse<CuocTroChuyenResponse>.Ok(await hoTroTuVanService.DongAsync(id, ct), "Đã đóng cuộc trò chuyện");

    [HttpPut("{id:guid}/da-doc")]
    public async Task<ApiResponse<bool>> DanhDauDaDoc(Guid id, CancellationToken ct)
    {
        await hoTroTuVanService.DanhDauDaDocAsync(id, ct);
        return ApiResponse<bool>.Ok(true);
    }
}
