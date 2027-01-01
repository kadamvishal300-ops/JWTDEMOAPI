using LiteBus.Commands.Abstractions;
namespace JWTDEMO.Application.Users.RegisterUser;

public record RegisterUserCommand(string Email, string FirstName, string LastName, string Password) : ICommand<Guid>;

