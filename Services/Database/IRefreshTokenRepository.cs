using API.Models.Entities;

namespace API.Services.Database
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> GetRefreshTokenByUserId(int userId);
        Task AppendRefreshToken(RefreshToken refreshToken);
        Task RemoveRefreshTokenByValue(string value);
    }
}