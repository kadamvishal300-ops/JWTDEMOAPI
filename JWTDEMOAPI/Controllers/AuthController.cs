using JWTDEMO.Application.Users.AuthenticateUser;
using JWTDEMO.Application.Users.RegisterUser;
using LiteBus.Commands.Abstractions;
using JWTDEMO.API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace JWTDEMO.API.Controllers
{
    [ApiController]
    [Route("api/auth")]    
    public class AuthController(ICommandMediator commandMediator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            await commandMediator.SendAsync(
                new RegisterUserCommand(
                    FirstName: request.FirstName,
                    LastName: request.LastName,
                    Password: request.Password,
                    Email: request.Email                    
                   
                    ));
            return Ok();
        }
        [HttpPost("login")]
        public async Task<AuthenticateUserDto> Login(LoginUserRequest request)
        {
            return await commandMediator.SendAsync(
                new AuthentcateUserCommand(
                   Email: request.Email,
                   Password: request.Password
                    ));
        }
        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok("You are authenicated");
        }
    }
}
