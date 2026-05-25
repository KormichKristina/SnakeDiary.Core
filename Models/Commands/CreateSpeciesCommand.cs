using MediatR;

namespace API.Models.Commands
{
    public record CreateSpeciesCommand:IRequest
    {
        public string Name{get;set;} = null!;
        public string ShiftInfo{get;set;} = null!;
        public string FeedInfo{get;set;} = null!;
        public string AboutInfo{get;set;} = null!;
        public string ImgUrl{get;set;} = null!;

    }
}