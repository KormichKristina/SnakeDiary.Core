using System.IdentityModel.Tokens.Jwt;
using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Entities;
using API.Services.Auth;
using MediatR;

namespace API.Services.Database
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand,TokenPair>
    {
        private readonly IUserRepository userRepository;
        private readonly IAccessTokenGenerator accessTokenGenerator;
        private readonly IRefreshTokenGenerator refreshTokenGenerator;
        private readonly IRefreshTokenRepository refreshTokenRepository;
        public CreateUserHandler(
            IUserRepository userRepository, 
            IAccessTokenGenerator accessTokenGenerator,
            IRefreshTokenGenerator refreshTokenGenerator,
            IRefreshTokenRepository refreshTokenRepository)
        {
            this.userRepository = userRepository;
            this.accessTokenGenerator=accessTokenGenerator;
            this.refreshTokenGenerator=refreshTokenGenerator;
            this.refreshTokenRepository=refreshTokenRepository;
        }

        public async Task<TokenPair> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {

            var refreshToken = refreshTokenGenerator.GenerateToken();
            await refreshTokenRepository.AppendRefreshToken(refreshToken);

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User{
                Name = request.Name, 
                Email = request.Email, 
                PasswordHash = passwordHash,
                RefreshTokensId = refreshToken.Id
            };

            await userRepository.AppendUser(user);

            var access = accessTokenGenerator.GenerateToken(user);

            return new TokenPair(new JwtSecurityTokenHandler().WriteToken(access),refreshToken.Value);
        }
    }
}