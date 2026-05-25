using API.Models.DTOs;
using MediatR;

namespace API.Models.Commands
{
    public record LogoutCommand:IRequest
    {
        public string RefreshToken{get;set;} = null!;

    }
}