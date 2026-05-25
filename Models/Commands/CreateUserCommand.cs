using API.Models.DTOs;
using MediatR;

namespace API.Models.Commands
{
    public record CreateUserCommand:IRequest<TokenPair>
    {
        public string Name{get;set;} = null!;
        public string Password{get;set;} = null!;
        public string Email{get;set;} = null!;

    }
}