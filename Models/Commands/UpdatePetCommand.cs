using MediatR;

namespace API.Models.Commands
{
    public record UpdatePetCommand:IRequest
    {
        public int Id{get;set;}
        public DateTime? WhenBorn{get;set;}
        public string? Name{get;set;}
        public string? Morph{get;set;}
        public int? Age{get;set;}
        public string? Gender{get;set;}
        public string? Species{get;set;}

    }
}