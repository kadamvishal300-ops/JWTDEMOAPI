using JWTDEMO.Application.Security;
using JWTDEMO.Domain.Users;
using JWTDEMO.Application.Users.AuthenticateUser;
using LiteBus.Commands.Abstractions;

namespace JWTDEMO.Application.Users.AuthenticateUser;

internal sealed class AuthenticateUserCommandHandler(IAuthService authService)
    : ICommandHandler<AuthentcateUserCommand, AuthenticateUserDto>
{
    public async Task<AuthenticateUserDto> HandleAsync(
        AuthentcateUserCommand request,
        CancellationToken cancellationToken )
    {
        var token = await authService.ValidateUserAsync(request.Email, request.Password);

        return new AuthenticateUserDto(token);
    }
}

