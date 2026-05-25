using API.Models.Commands;
using API.Models.Entities;
using MediatR;

namespace API.Services.Database
{
    public class AddLastFeedHandler : IRequestHandler<AddLastFeedCommand>
    {
        private readonly IPetRepository petRepository;
        public AddLastFeedHandler(IPetRepository petRepository)
        {
            this.petRepository=petRepository;
        }

        public async Task Handle(AddLastFeedCommand request, CancellationToken cancellationToken)
        {
            
            await petRepository.UpdateLastFeed(request.Id, request.LastFeed);
        }
    }
}