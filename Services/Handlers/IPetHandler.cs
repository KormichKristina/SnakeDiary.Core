
using API.Models.Commands;
using API.Models.DTOs;

namespace API.Services.Handlers
{
    public interface IPetHandler
    {
        Task AppendPet(CreatePetCommand command);
        Task<IEnumerable<PetFullInfo>> GetPets();
        Task<PetFullInfo> GetPetById(int id);
        Task DeletePet(int id);
        Task UpdatePet(UpdatePetCommand command);
        Task AddLastShift(AddLastShiftCommand command);
        Task AddLastFeed(AddLastFeedCommand command);
    }
}