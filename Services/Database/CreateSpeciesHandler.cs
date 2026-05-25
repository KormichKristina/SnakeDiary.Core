using API.Models.Commands;
using API.Models.Entities;
using MediatR;

namespace API.Services.Database
{
    public class CreateSpeciesHandler : IRequestHandler<CreateSpeciesCommand>
    {
        private readonly ISpeciesRepository speciesRepository;
        public CreateSpeciesHandler(ISpeciesRepository speciesRepository)
        {
            this.speciesRepository=speciesRepository;
        }
        public async Task Handle(CreateSpeciesCommand request, CancellationToken cancellationToken)
        {
            await speciesRepository.AppendSpecies(
            new Species
            {
                Name = request.Name, 
                ShiftInfo=request.ShiftInfo,
                FeedInfo = request.FeedInfo,
                AboutInfo = request.AboutInfo,
                ImgUrl = request.ImgUrl
            }
            );
        }
    }
}