using JWTDEMO.Domain.Users;
namespace JWTDEMO.Application.Security;
public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
