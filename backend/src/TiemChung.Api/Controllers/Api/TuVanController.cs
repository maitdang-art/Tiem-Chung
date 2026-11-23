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

    [HttpGet("{id}")]
    public async Task<ApiResponse<ChiTietCuocTroChuyenResponse>> Lay(string id, CancellationToken ct) =>
        ApiResponse<ChiTietCuocTroChuyenResponse>.Ok(await hoTroTuVanService.LayAsync(id, ct));

    [HttpPost("{id}/tiep-nhan")]
    public async Task<ApiResponse<CuocTroChuyenResponse>> TiepNhan(string id, CancellationToken ct) =>
        ApiResponse<CuocTroChuyenResponse>.Ok(await hoTroTuVanService.TiepNhanAsync(id, ct), "Đã tiếp nhận yêu cầu tư vấn");

    [HttpPost("{id}/tin-nhan")]
    public async Task<ApiResponse<TinNhanResponse>> GuiTinNhan(string id, GuiTinNhanRequest request, CancellationToken ct) =>
        ApiResponse<TinNhanResponse>.Ok(await hoTroTuVanService.GuiTinNhanAsync(id, request, ct));

    [HttpPost("{id}/dong")]
    public async Task<ApiResponse<CuocTroChuyenResponse>> Dong(string id, CancellationToken ct) =>
        ApiResponse<CuocTroChuyenResponse>.Ok(await hoTroTuVanService.DongAsync(id, ct), "Đã đóng cuộc trò chuyện");

    [HttpPut("{id}/da-doc")]
    public async Task<ApiResponse<bool>> DanhDauDaDoc(string id, CancellationToken ct)
    {
        await hoTroTuVanService.DanhDauDaDocAsync(id, ct);
        return ApiResponse<bool>.Ok(true);
    }
}
