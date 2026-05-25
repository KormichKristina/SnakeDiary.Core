using MediatR;

namespace API.Models.Commands
{
    public record DeletePetCommand:IRequest
    {
        public int Id{get;set;}
    }
}