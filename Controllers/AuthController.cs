using API.Models.Commands;
using API.Services.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController, Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthHandler authHandler;
        public AuthController(IAuthHandler authHandler)
        {
            this.authHandler=authHandler;
        }

        [HttpPost("register")]
        public async Task<IResult> Register([FromBody] CreateUserCommand command)
        {
            var result = await authHandler.Register(command);
            HttpContext.Response.Cookies.Append("RefreshToken", result.RefreshToken);
            return Results.Ok(result.AccessToken);
        }
        [HttpPost("login")]
        public async Task<IResult> Login([FromBody] LoginCommand command)
        {
            var tokenPair = await authHandler.Login(command);
            HttpContext.Response.Cookies.Append("RefreshToken", tokenPair.RefreshToken);
            return Results.Ok(tokenPair.AccessToken);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IResult> Logout()
        {
            await authHandler.Logout(HttpContext);
            return Results.Ok();
        }

        [HttpPost("tokens/update")]
        public async Task<IResult> UpdateToken()
        {
            var refresh = HttpContext.Request.Cookies["RefreshToken"];
            var access = await authHandler.UpdateAccessToken(refresh);
            return Results.Ok(access);
        }
        
        [HttpPost("users/{id:int}")]
        public async Task<IResult> GetUser(int id)
        {
            var user = await authHandler.GetUserById(id);
            return Results.Ok(user);
        }
    }
}