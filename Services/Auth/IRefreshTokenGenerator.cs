using API.Models.Entities;

namespace API.Services.Auth
{
    public interface IRefreshTokenGenerator
    {
        RefreshToken GenerateToken();
    }
}