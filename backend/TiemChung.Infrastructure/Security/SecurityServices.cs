using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Options;

namespace TiemChung.Infrastructure.Security;

public class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string matKhau) => BCrypt.Net.BCrypt.HashPassword(matKhau);
    public bool Verify(string matKhau, string matKhauDaBam) => BCrypt.Net.BCrypt.Verify(matKhau, matKhauDaBam);
}

public class JwtTokenService(IOptions<JwtOptions> options) : ITokenService
{
    /// <summary>Tên claim – Api đọc lại các claim này trong CurrentUser.</summary>
    public const string ClaimVaiTro = "role";
    public const string ClaimCoSo = "maCoSo";

    private readonly JwtOptions _opt = options.Value;

    public AccessToken TaoAccessToken(Guid maTaiKhoan, string hoTen, string vaiTro, Guid? maCoSo)
    {
        var hetHan = DateTime.UtcNow.AddMinutes(_opt.AccessTokenPhut);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, maTaiKhoan.ToString()),
            new(JwtRegisteredClaimNames.Name, hoTen),
            new(ClaimVaiTro, vaiTro),
        };
        if (maCoSo is { } coSo) claims.Add(new Claim(ClaimCoSo, coSo.ToString()));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _opt.Issuer,
            Audience = _opt.Audience,
            Expires = hetHan,
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Secret)), SecurityAlgorithms.HmacSha256),
        });
        return new AccessToken(token, hetHan);
    }
}
