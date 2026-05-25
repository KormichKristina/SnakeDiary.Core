using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Entities;
using MediatR;

namespace API.Services.Database
{
    public class UpdatePetHandler : IRequestHandler<UpdatePetCommand>
    {
        private readonly IPetRepository petRepository;
        public UpdatePetHandler(IPetRepository petRepository)
        {
            this.petRepository=petRepository;
        }

        public async Task Handle(UpdatePetCommand request, CancellationToken cancellationToken)
        {
            var pet = await petRepository.GetPetById(request.Id);
            var petInfo = new PetInfo{
                Id = request.Id,
                Name = request.Name??pet.Name, 
                Age = request.Age??pet.Age, 
                Gender = request.Gender??pet.Gender,
                WhenBorn = request.WhenBorn?? pet.WhenBorn,
                Morph = request.Morph??pet.Morph,
                Species = request.Species??pet.Species
            };
            await petRepository.UpdatePetInfo(petInfo);
        }
    }
}