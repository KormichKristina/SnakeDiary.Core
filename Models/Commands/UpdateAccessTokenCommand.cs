using API.Models.DTOs;
using MediatR;

namespace API.Models.Commands
{
    public record UpdateAccessTokenCommand:IRequest<string>
    {
        public string RefreshToken{get;set;} = null!;

    }
}