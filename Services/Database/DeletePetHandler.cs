using API.Models.Commands;
using MediatR;

namespace API.Services.Database
{
    public class DeletePetHandler : IRequestHandler<DeletePetCommand>
    {
        private readonly IPetRepository petRepository;
        public DeletePetHandler(IPetRepository petRepository)
        {
            this.petRepository=petRepository;
        }

        public async Task Handle(DeletePetCommand request, CancellationToken cancellationToken)
        {
            await petRepository.DeletePet(request.Id);
        }
    }
}