using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Route("api/thanh-toan-online")]
public class ThanhToanOnlineController(IThanhToanOnlineService thanhToanService) : ControllerBase
{
    [HttpPost("{maPhieu:guid}")]
    [Authorize(Roles = VaiTros.NguoiDan)]
    public async Task<ApiResponse<TaoThanhToanResponse>> Tao(Guid maPhieu, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "127.0.0.1";
        return ApiResponse<TaoThanhToanResponse>.Ok(await thanhToanService.TaoAsync(maPhieu, ip, ct), "Đang chuyển sang cổng thanh toán");
    }

    /// <summary>Trang kết quả của frontend gửi lại tham số cổng thanh toán trả về. Dữ liệu được bảo vệ bằng chữ ký.</summary>
    [HttpPost("xac-nhan")]
    [AllowAnonymous]
    public async Task<ApiResponse<KetQuaThanhToanResponse>> XacNhan(XacNhanThanhToanRequest request, CancellationToken ct) =>
        ApiResponse<KetQuaThanhToanResponse>.Ok(await thanhToanService.XacNhanAsync(request.ThamSo, ct));

    /// <summary>IPN: VNPay gọi trực tiếp (khai báo URL này trên cổng merchant). Phản hồi đúng định dạng VNPay, không bọc ApiResponse.</summary>
    [HttpGet("vnpay-ipn")]
    [AllowAnonymous]
    public async Task<VnPayIpnResponse> VnPayIpn(CancellationToken ct) =>
        await thanhToanService.XuLyIpnAsync(Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString()), ct);
}
