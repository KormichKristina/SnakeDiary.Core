using MediatR;

namespace API.Models.Commands
{
    public record AddLastFeedCommand:IRequest
    {
        public int Id{get;set;}
        public DateTime LastFeed{get;set;}

    }
}