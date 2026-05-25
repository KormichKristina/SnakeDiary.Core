using System.Security.Cryptography;
using API.Models.Entities;
using Microsoft.IdentityModel.Tokens;

namespace API.Services.Auth
{
    public class RefreshTokenGenerator : IRefreshTokenGenerator
    {
        private readonly RefreshTokenSettings settings;
        public RefreshTokenGenerator(RefreshTokenSettings refreshTokenSettings)
        {
            settings = refreshTokenSettings;
        }

        public RefreshToken GenerateToken()
        {
            var hash = BCrypt.Net.BCrypt.GenerateSalt();
            var token = new RefreshToken{Value = hash, Expires = DateTime.UtcNow.Add(settings.Expires)};
            return token;
        }
    }
}