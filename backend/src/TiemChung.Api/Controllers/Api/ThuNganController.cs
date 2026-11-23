using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.LeTanThuNgan)]
[Route("api/thu-ngan")]
public class ThuNganController(IThuNganService thuNganService) : ControllerBase
{
    [HttpPost("{maPhieu}/thu-tien")]
    public async Task<ApiResponse<string>> ThuTien(string maPhieu, ThuTienRequest request, CancellationToken ct) =>
        ApiResponse<string>.Ok(await thuNganService.ThuTienAsync(maPhieu, request, ct), "Đã thu tiền");

    [HttpPost("{maPhieu}/hoa-don")]
    public async Task<ApiResponse<HoaDonResponse>> LapHoaDon(string maPhieu, LapHoaDonRequest request, CancellationToken ct) =>
        ApiResponse<HoaDonResponse>.Ok(await thuNganService.LapHoaDonAsync(maPhieu, request, ct), "Đã lập hóa đơn");

    [HttpGet("{maPhieu}/hoa-don")]
    public async Task<ApiResponse<HoaDonResponse>> LayHoaDon(string maPhieu, CancellationToken ct) =>
        ApiResponse<HoaDonResponse>.Ok(await thuNganService.LayHoaDonAsync(maPhieu, ct));
}
