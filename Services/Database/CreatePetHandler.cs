
using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Entities;
using MediatR;

namespace API.Services.Database
{
    public class CreatePetHandler : IRequestHandler<CreatePetCommand>
    {
        private readonly IPetRepository petRepository;
        public CreatePetHandler(IPetRepository petRepository)
        {
            this.petRepository=petRepository;
        }

        public async Task Handle(CreatePetCommand request, CancellationToken cancellationToken)
        {
            var petFullInfo = new PetFullInfo{
                Name = request.Name, 
                Age = request.Age, 
                CardCreated = DateTime.Now, 
                Gender = request.Gender, 
                Morph = request.Morph, 
                UsersId = request.UsersId, 
                WhenBorn = request.WhenBorn,
                Species = request.Species
            };
            await petRepository.AppendPet(petFullInfo);
        }
    }
}