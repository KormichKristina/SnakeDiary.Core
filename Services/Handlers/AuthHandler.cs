using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Entities;
using API.Models.Query;
using MediatR;

namespace API.Services.Handlers
{
    public class AuthHandler : IAuthHandler
    {
        private readonly IMediator mediator;
        public AuthHandler(IMediator mediator)
        {
            this.mediator=mediator;
        }

        public async Task<User> GetUserById(int id)
        {
            var user = await mediator.Send(new GetUserByIdQuery{Id = id});
            return user;
        }

        public async Task<TokenPair> Login(LoginCommand command)
        {
            var tokenPair = await mediator.Send(command);
            return tokenPair;
        }

        public async Task Logout(HttpContext context)
        {
            var token = context.Request.Cookies["RefreshToken"]!;
            var command = new LogoutCommand{RefreshToken = token};
            await mediator.Send(command);
            context.Response.Cookies.Delete("RefreshToken");
        }

        public async Task<TokenPair> Register(CreateUserCommand command)
        {
            var userCommand = new CreateUserCommand{Name = command.Name, Email = command.Email, Password = command.Password};
            var tokens = await mediator.Send(userCommand);
            return tokens;
        }

        public async Task<string> UpdateAccessToken(string refresh)
        {
            var command = new UpdateAccessTokenCommand{RefreshToken =refresh};
            string token = await mediator.Send(command);
            return token;
        }
    }
}