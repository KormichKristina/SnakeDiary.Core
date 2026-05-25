using System.IdentityModel.Tokens.Jwt;
using API.Exceptions.Custom;
using API.Models.Commands;
using API.Models.Entities;
using API.Services.Auth;
using MediatR;

namespace API.Services.Database
{
    public class UpdateAccessTokenHandler : IRequestHandler<UpdateAccessTokenCommand,string>
    {
        private readonly IUserRepository userRepository;
        private readonly IAccessTokenGenerator accessTokenGenerator;
        private readonly IRefreshTokenRepository refreshTokenRepository;
        public UpdateAccessTokenHandler(IUserRepository userRepository, IAccessTokenGenerator accessTokenGenerator, IRefreshTokenRepository refreshTokenRepository)
        {
            this.userRepository=userRepository;
            this.accessTokenGenerator = accessTokenGenerator;
            this.refreshTokenRepository=refreshTokenRepository;
        }

        public async Task<string> Handle(UpdateAccessTokenCommand request, CancellationToken cancellationToken)
        {
            
            var currentUser = await userRepository.GetUserByRefreshToken(request.RefreshToken);
            var refreshToken = await refreshTokenRepository.GetRefreshTokenByUserId(currentUser.Id);
            
            if(refreshToken.Expires>=DateTime.UtcNow)
                throw new RefreshTokenExpiredException("Токен истек");

            var newToken = accessTokenGenerator.GenerateToken(currentUser);
            return new JwtSecurityTokenHandler().WriteToken(newToken);
        }
    }
}