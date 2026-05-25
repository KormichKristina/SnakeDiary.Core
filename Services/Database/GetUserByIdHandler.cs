using API.Models.DTOs;
using API.Models.Entities;
using API.Models.Query;
using MediatR;

namespace API.Services.Database
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, User>
    {
        private readonly IUserRepository userRepository;
        public GetUserByIdHandler(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public async Task<User> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetUserById(request.Id);
            return user;
        }
    }
}