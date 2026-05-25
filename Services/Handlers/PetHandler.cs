
using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Query;
using MediatR;

namespace API.Services.Handlers
{
    public class PetHandler : IPetHandler
    {
        private readonly IMediator mediator;
        public PetHandler(IMediator mediator)
        {
            this.mediator=mediator;
        }
        public async Task AppendPet(CreatePetCommand command)
        {
            await mediator.Send(command);
        }

        public async Task DeletePet(int id)
        {
            await mediator.Send(new DeletePetCommand{Id = id});
        }

        public async Task<PetFullInfo> GetPetById(int id)
        {
            var result = await mediator.Send(new GetPetByIdQuery{Id = id});
            return result;
        }

        public async Task<IEnumerable<PetFullInfo>> GetPets()
        {
            var result = await mediator.Send(new GetPetsQuery());
            return result;
        }

        public async Task UpdatePet(UpdatePetCommand command)
        {
            await mediator.Send(command);
        }

        public async Task AddLastFeed(AddLastFeedCommand command)
        {
            await mediator.Send(command);
        }
        public async Task AddLastShift(AddLastShiftCommand command)
        {
            await mediator.Send(command);
        }
    }
}