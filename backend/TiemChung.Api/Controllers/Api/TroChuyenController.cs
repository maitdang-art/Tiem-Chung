using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Dtos.TroChuyen.Responses;
using TiemChung.Application.Services.Interfaces;

namespace TiemChung.Api.Controllers.Api;

/// <summary>
/// Chatbot tư vấn cho người dân và khách. Khách chưa đăng nhập gửi mã phiên ngẫu nhiên do trình duyệt sinh
/// trong header <c>X-Phien-Khach</c>; người đã đăng nhập dùng token như bình thường.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/tro-chuyen")]
public class TroChuyenController(ITroChuyenService troChuyenService) : ControllerBase
{
    private const string HeaderPhienKhach = "X-Phien-Khach";

    [HttpPost]
    public async Task<ApiResponse<CuocTroChuyenResponse>> Tao(
        TaoCuocTroChuyenRequest request, [FromHeader(Name = HeaderPhienKhach)] string? phienKhach, CancellationToken ct) =>
        ApiResponse<CuocTroChuyenResponse>.Ok(await troChuyenService.TaoAsync(request, phienKhach, ct));

    [HttpGet]
    public async Task<ApiResponse<List<CuocTroChuyenResponse>>> LayCuaToi(
        [FromHeader(Name = HeaderPhienKhach)] string? phienKhach, CancellationToken ct) =>
        ApiResponse<List<CuocTroChuyenResponse>>.Ok(await troChuyenService.LayCuaToiAsync(phienKhach, ct));

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<ChiTietCuocTroChuyenResponse>> Lay(
        Guid id, [FromHeader(Name = HeaderPhienKhach)] string? phienKhach, CancellationToken ct) =>
        ApiResponse<ChiTietCuocTroChuyenResponse>.Ok(await troChuyenService.LayAsync(id, phienKhach, ct));

    [HttpPost("{id:guid}/tin-nhan")]
    public async Task<ApiResponse<GuiTinNhanResponse>> GuiTinNhan(
        Guid id, GuiTinNhanRequest request, [FromHeader(Name = HeaderPhienKhach)] string? phienKhach, CancellationToken ct) =>
        ApiResponse<GuiTinNhanResponse>.Ok(await troChuyenService.GuiTinNhanAsync(id, request, phienKhach, ct));

    [HttpPost("{id:guid}/gap-nhan-vien")]
    public async Task<ApiResponse<CuocTroChuyenResponse>> GapNhanVien(
        Guid id, [FromHeader(Name = HeaderPhienKhach)] string? phienKhach, CancellationToken ct) =>
        ApiResponse<CuocTroChuyenResponse>.Ok(
            await troChuyenService.GapNhanVienAsync(id, phienKhach, ct), "Đã gửi yêu cầu tới nhân viên tư vấn");

    [HttpPut("{id:guid}/ho-so")]
    public async Task<ApiResponse<CuocTroChuyenResponse>> DoiHoSo(
        Guid id, DoiHoSoTroChuyenRequest request, [FromHeader(Name = HeaderPhienKhach)] string? phienKhach, CancellationToken ct) =>
        ApiResponse<CuocTroChuyenResponse>.Ok(await troChuyenService.DoiHoSoAsync(id, request, phienKhach, ct));

    [HttpPut("{id:guid}/da-doc")]
    public async Task<ApiResponse<bool>> DanhDauDaDoc(
        Guid id, [FromHeader(Name = HeaderPhienKhach)] string? phienKhach, CancellationToken ct)
    {
        await troChuyenService.DanhDauDaDocAsync(id, phienKhach, ct);
        return ApiResponse<bool>.Ok(true);
    }
}
