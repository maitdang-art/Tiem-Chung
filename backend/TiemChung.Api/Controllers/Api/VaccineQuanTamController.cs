using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Api.Controllers.Api;

[ApiController]
[Authorize(Roles = VaiTros.NguoiDan)]
[Route("api/vaccine-quan-tam")]
public class VaccineQuanTamController(IVaccineQuanTamService quanTamService) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<List<VaccineQuanTamResponse>>> LayCuaToi(CancellationToken ct) =>
        ApiResponse<List<VaccineQuanTamResponse>>.Ok(await quanTamService.LayCuaToiAsync(ct));

    /// <summary>Bật/tắt quan tâm; data = true nếu vaccine đang được quan tâm sau thao tác.</summary>
    [HttpPost("{maVaccine:guid}")]
    public async Task<ApiResponse<bool>> DoiTrangThai(Guid maVaccine, CancellationToken ct)
    {
        var dangQuanTam = await quanTamService.DoiTrangThaiAsync(maVaccine, ct);
        return ApiResponse<bool>.Ok(dangQuanTam, dangQuanTam ? "Đã thêm vào vaccine quan tâm" : "Đã bỏ quan tâm vaccine");
    }
}
