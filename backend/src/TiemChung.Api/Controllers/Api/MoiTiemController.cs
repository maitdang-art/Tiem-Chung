using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

/// <summary>
/// Mời tiêm chủng mở rộng cho lễ tân trạm (đợt của cơ sở mình) và quản trị viên (mọi đợt):
/// xem đợt, gửi lời mời, danh sách hồ sơ chưa có tài khoản cần gọi điện và ghi kết quả liên hệ.
/// </summary>
[ApiController]
[Authorize(Roles = VaiTros.LeTanThuNgan + "," + VaiTros.QuanTriVien)]
[Route("api/moi-tiem")]
public class MoiTiemController(IMoiTiemService moiTiemService) : ControllerBase
{
    [HttpGet("dot")]
    public async Task<ApiResponse<List<DotMoiTiemResponse>>> LayDot(CancellationToken ct) =>
        ApiResponse<List<DotMoiTiemResponse>>.Ok(await moiTiemService.LayDotAsync(ct));

    [HttpGet("dot/{maDot}")]
    public async Task<ApiResponse<XemTruocMoiTiemResponse>> XemTruoc(string maDot, CancellationToken ct) =>
        ApiResponse<XemTruocMoiTiemResponse>.Ok(await moiTiemService.XemTruocAsync(maDot, ct));

    [HttpPost("dot/{maDot}/gui")]
    public async Task<ApiResponse<KetQuaMoiTiemResponse>> Gui(string maDot, CancellationToken ct)
    {
        var kq = await moiTiemService.GuiAsync(maDot, ct);
        return ApiResponse<KetQuaMoiTiemResponse>.Ok(kq, ThongDiep(kq));
    }

    [HttpGet("dot/{maDot}/can-lien-he")]
    public async Task<ApiResponse<List<LienHeMoiTiemResponse>>> CanLienHe(string maDot, CancellationToken ct) =>
        ApiResponse<List<LienHeMoiTiemResponse>>.Ok(await moiTiemService.LayCanLienHeAsync(maDot, ct));

    [HttpPut("{maMoiTiem}")]
    public async Task<ApiResponse<bool>> CapNhatLienHe(string maMoiTiem, CapNhatLienHeMoiTiemRequest request, CancellationToken ct)
    {
        await moiTiemService.CapNhatLienHeAsync(maMoiTiem, request, ct);
        return ApiResponse<bool>.Ok(true, "Đã lưu kết quả liên hệ");
    }

    internal static string ThongDiep(KetQuaMoiTiemResponse kq) => kq.Tong == 0
        ? "Không có hồ sơ nào cần mời thêm"
        : $"Đã gửi lời mời tới {kq.SoTaiKhoan} tài khoản" + (kq.SoHoSoCanLienHe > 0 ? $", thêm {kq.SoHoSoCanLienHe} hồ sơ vào danh sách cần liên hệ" : "");
}
