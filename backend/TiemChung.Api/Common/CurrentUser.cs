using System.IdentityModel.Tokens.Jwt;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Infrastructure.Security;

namespace TiemChung.Api.Common;

/// <summary>Đọc người dùng hiện tại từ JWT của request.</summary>
public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? MaTaiKhoan => DocClaim(JwtRegisteredClaimNames.Sub);
    public string? VaiTro => DocClaim(JwtTokenService.ClaimVaiTro);
    public string? MaCoSo => DocClaim(JwtTokenService.ClaimCoSo);

    private string? DocClaim(string claim) =>
        accessor.HttpContext?.User.FindFirst(claim)?.Value is { Length: > 0 } giaTri ? giaTri : null;
}
