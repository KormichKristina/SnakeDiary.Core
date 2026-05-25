using API.Models.DTOs;
using MediatR;

namespace API.Models.Commands
{
    public record LoginCommand:IRequest<TokenPair>
    {
        public string Email{get;set;} = null!;
        public string Password{get;set;} = null!;

    }
}