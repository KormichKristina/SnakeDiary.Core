
using MediatR;

namespace API.Models.Commands
{
    public record CreateGenderCommand:IRequest
    {
        public string Name{get;set;} = null!;

    }
}