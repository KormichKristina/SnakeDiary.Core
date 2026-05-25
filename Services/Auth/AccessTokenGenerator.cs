

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.Models.Entities;
using Microsoft.IdentityModel.Tokens;

namespace API.Services.Auth
{
    public class AccessTokenGenerator : IAccessTokenGenerator
    {
        private readonly AccessTokenSettings settings;
        public AccessTokenGenerator(AccessTokenSettings accessTokenSettings)
        {
            settings = accessTokenSettings;
        }
        public JwtSecurityToken GenerateToken(User user)
        {
            Claim[] claims = [new Claim("Id", user.Id.ToString()),new Claim("Name", user.Name)];

            var signingCredentials = new SigningCredentials(settings.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer:settings.Issuer, 
                audience: settings.Audience, 
                claims: claims, expires: DateTime.UtcNow.Add(settings.Expires),
                signingCredentials:signingCredentials);
            
            return token;
        }
    }
}