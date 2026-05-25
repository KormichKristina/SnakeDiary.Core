using MediatR;

namespace API.Models.Commands
{
    public record AddLastShiftCommand:IRequest
    {
        public int Id{get;set;}
        public DateTime LastShift{get;set;}

    }
}