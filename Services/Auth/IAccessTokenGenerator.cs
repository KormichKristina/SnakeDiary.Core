
using System.IdentityModel.Tokens.Jwt;
using API.Models.Entities;

namespace API.Services.Auth
{
    public interface IAccessTokenGenerator
    {
        JwtSecurityToken GenerateToken(User user);
    }
}