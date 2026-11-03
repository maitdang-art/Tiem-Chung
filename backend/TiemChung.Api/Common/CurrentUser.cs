using System.IdentityModel.Tokens.Jwt;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Infrastructure.Security;

namespace TiemChung.Api.Common;

/// <summary>Đọc người dùng hiện tại từ JWT của request.</summary>
public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? MaTaiKhoan => DocGuid(JwtRegisteredClaimNames.Sub);
    public string? VaiTro => accessor.HttpContext?.User.FindFirst(JwtTokenService.ClaimVaiTro)?.Value;
    public Guid? MaCoSo => DocGuid(JwtTokenService.ClaimCoSo);

    private Guid? DocGuid(string claim) =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirst(claim)?.Value, out var id) ? id : null;
}
