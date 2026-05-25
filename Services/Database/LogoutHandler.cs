using API.Models.Commands;
using API.Services.Auth;
using MediatR;

namespace API.Services.Database
{
    public class LogoutHandler : IRequestHandler<LogoutCommand>
    {
        private readonly IRefreshTokenRepository refreshTokenRepository;
        private readonly IRefreshTokenGenerator refreshTokenGenerator;
        private readonly IUserRepository userRepository;
        public LogoutHandler(
            IRefreshTokenRepository refreshTokenRepository, 
            IRefreshTokenGenerator refreshTokenGenerator,
            IUserRepository userRepository)
        {
            this.refreshTokenRepository=refreshTokenRepository;
            this.refreshTokenGenerator=refreshTokenGenerator;
            this.userRepository=userRepository;
        }

        public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            // var token = refreshTokenGenerator.GenerateToken();
            // await refreshTokenRepository.AppendRefreshToken(token);
            // await userRepository.ChangeUserRefreshToken(token.Id, request.RefreshToken);
            // await refreshTokenRepository.RemoveRefreshTokenByValue(request.RefreshToken);
        }
    }
}