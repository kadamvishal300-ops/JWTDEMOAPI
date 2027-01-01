using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JWTDEMO.Application.Security;
using JWTDEMO.Domain.Users;
using Microsoft.IdentityModel.Tokens;


namespace JWTDEMO.Infrastructure.Security;

public class JwtTokenGenerator(JwtSettings settings) : IJwtTokenGenerator
{
    public string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);

    }
}

//using System.Security.Claims;
//using System.Text;
//using JWTDEMO.Application.Security;
//using JWTDEMO.Domain.Users;
//using Microsoft.Extensions.Options;
//using Microsoft.IdentityModel.JsonWebTokens;
//using Microsoft.IdentityModel.Tokens;

//namespace JWTDEMO.Infrastructure.Security;

//public sealed class JwtTokenGenerator(IOptions<JwtSettings> jwtOptions) : IJwtTokenGenerator
//{
//    private readonly JwtSettings _settings = jwtOptions.Value;

//    public string GenerateToken(User user)
//    {
//        ArgumentNullException.ThrowIfNull(user);

//        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
//        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//        var claims = new Dictionary<string, object>
//        {
//            [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
//            [JwtRegisteredClaimNames.Email] = user.Email,
//        }

//        var tokenDescriptor = new SecurityTokenDescriptor
//        {
//            Issuer = _settings.Issuer,
//            Audience = _settings.Audience,
//            Claims = claims,
//            Expires = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
//            SigningCredentials = creds
//        };

//        return new JsonWebTokenHandler().CreateToken(tokenDescriptor);
//    }
//}
