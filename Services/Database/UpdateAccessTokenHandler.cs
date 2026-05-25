using System.IdentityModel.Tokens.Jwt;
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
        public UpdateAccessTokenHandler(IUserRepository userRepository, IAccessTokenGenerator accessTokenGenerator)
        {
            this.userRepository=userRepository;
            this.accessTokenGenerator = accessTokenGenerator;
        }

        public async Task<string> Handle(UpdateAccessTokenCommand request, CancellationToken cancellationToken)
        {
            var currentUser = await userRepository.GetUserByRefreshToken(request.RefreshToken);
            var newToken = accessTokenGenerator.GenerateToken(currentUser);
            return new JwtSecurityTokenHandler().WriteToken(newToken);
        }
    }
}