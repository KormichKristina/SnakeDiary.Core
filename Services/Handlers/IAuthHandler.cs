using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Entities;

namespace API.Services.Handlers
{
    public interface IAuthHandler
    {
        Task<TokenPair> Register(CreateUserCommand command);
        Task<TokenPair> Login(LoginCommand command);
        Task<User> GetUserById(int id);
        Task Logout(HttpContext context);
        Task<string> UpdateAccessToken(string refreshToken);
    }
}