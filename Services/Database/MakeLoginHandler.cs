using System.IdentityModel.Tokens.Jwt;
using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Entities;
using API.Services.Auth;
using MediatR;

namespace API.Services.Database
{
    public class MakeLoginHandler : IRequestHandler<LoginCommand,TokenPair>
    {
        private readonly IUserRepository userRepository;
        private readonly IAccessTokenGenerator accessTokenGenerator;
        private readonly IRefreshTokenRepository refreshTokenRepository;
        private readonly IRefreshTokenGenerator refreshTokenGenerator;
        public MakeLoginHandler(
        IUserRepository userRepository, 
        IAccessTokenGenerator accessTokenGenerator, 
        IRefreshTokenRepository refreshTokenRepository,
        IRefreshTokenGenerator refreshTokenGenerator)
        {
            this.userRepository=userRepository;
            this.accessTokenGenerator=accessTokenGenerator;
            this.refreshTokenRepository=refreshTokenRepository;
            this.refreshTokenGenerator=refreshTokenGenerator;
        }

        private async Task<RefreshToken> GenerateNewToken(RefreshToken refreshToken)
        {
            var newToken = refreshTokenGenerator.GenerateToken();
            await refreshTokenRepository.AppendRefreshToken(newToken);
            await userRepository.ChangeUserRefreshToken(newToken.Id, refreshToken.Value);
            await refreshTokenRepository.RemoveRefreshTokenByValue(refreshToken.Value);

            return newToken;
        }

        public async Task<TokenPair> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetUserByEmailAndPassword(request.Email,request.Password);
            var access = accessTokenGenerator.GenerateToken(user);
            var refresh = await refreshTokenRepository.GetRefreshTokenByUserId(user.Id);

            var newToken = await GenerateNewToken(refresh);

            return new TokenPair(new JwtSecurityTokenHandler().WriteToken(access),newToken.Value);
        }
    }
}