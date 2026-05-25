
using API.Models.DTOs;
using API.Models.Entities;
using API.Models.Query;
using MediatR;

namespace API.Services.Database
{
    public class GetPetsHandler : IRequestHandler<GetPetsQuery,IEnumerable<PetFullInfo>>
    {
        private readonly IPetRepository petRepository;
        public GetPetsHandler(IPetRepository petRepository)
        {
            this.petRepository = petRepository;
        }

        public async Task<IEnumerable<PetFullInfo>> Handle(GetPetsQuery request, CancellationToken cancellationToken)
        {
            var result = await petRepository.GetPets();
            return result;
            
        }
    }
}