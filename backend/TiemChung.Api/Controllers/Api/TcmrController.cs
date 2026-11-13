using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>Tiêm chủng mở rộng phía người dân: xem đợt, lịch quốc gia (công khai); đăng ký, hủy đăng ký.</summary>
[ApiController]
[Authorize(Roles = VaiTros.NguoiDan)]
[Route("api/tcmr")]
public class TcmrController(IDangKyTcmrService dangKyTcmrService, ILichTcmrService lichTcmrService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("dot")]
    public async Task<ApiResponse<List<DotTiemResponse>>> DotDangMo(CancellationToken ct) =>
        ApiResponse<List<DotTiemResponse>>.Ok(await dangKyTcmrService.LayDotDangMoAsync(ct));

    [AllowAnonymous]
    [HttpGet("lich")]
    public async Task<ApiResponse<List<LichTcmrResponse>>> LichQuocGia(CancellationToken ct) =>
        ApiResponse<List<LichTcmrResponse>>.Ok(await lichTcmrService.LayDanhSachAsync(ct));

    [HttpGet("dot/{id}/ho-so")]
    public async Task<ApiResponse<List<HoSoTrongDotResponse>>> HoSoTrongDot(string id, CancellationToken ct) =>
        ApiResponse<List<HoSoTrongDotResponse>>.Ok(await dangKyTcmrService.LayHoSoTrongDotAsync(id, ct));

    [HttpPost("dot/{id}/dang-ky")]
    public async Task<ApiResponse<KetQuaDangKyTcmrResponse>> DangKy(string id, DangKyDotRequest request, CancellationToken ct)
    {
        var ketQua = await dangKyTcmrService.DangKyAsync(id, request, ct);
        return ApiResponse<KetQuaDangKyTcmrResponse>.Ok(ketQua, $"Đăng ký thành công – số phiếu {ketQua.SoDon}");
    }

    [HttpPut("phieu/{id}/huy")]
    public async Task<ApiResponse<bool>> Huy(string id, HuyDangKyRequest request, CancellationToken ct)
    {
        await dangKyTcmrService.HuyAsync(id, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã hủy đăng ký");
    }
}
