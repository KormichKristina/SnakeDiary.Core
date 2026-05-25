
using API.Models.DTOs;
using API.Models.Entities;
using API.Models.Query;
using MediatR;

namespace API.Services.Database
{
    public class GetPetByIdHandler : IRequestHandler<GetPetByIdQuery,PetFullInfo>
    {
        private readonly IPetRepository petRepository;
        public GetPetByIdHandler(IPetRepository petRepository)
        {
            this.petRepository = petRepository;
        }

        public async Task<PetFullInfo> Handle(GetPetByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await petRepository.GetPetById(request.Id);
            return result;
        }
    }
}