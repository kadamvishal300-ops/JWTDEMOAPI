using LiteBus.Commands.Abstractions;

namespace JWTDEMO.Application.Users.AuthenticateUser;

public record AuthentcateUserCommand(string Email, string Password) : ICommand<AuthenticateUserDto>;

