
using API.Models.DTOs;
using API.Models.Entities;

namespace API.Services.Database
{
    public interface IPetRepository
    {
        Task AppendPet (PetFullInfo petFullInfo);
        Task<IEnumerable<PetFullInfo>> GetPets();
        Task<PetFullInfo> GetPetById(int id);
        Task DeletePet(int id);
        Task UpdatePetInfo(PetInfo petInfo);
        Task UpdateLastShift(int id, DateTime lastShift);
        Task UpdateLastFeed(int id, DateTime lastFeed);
    }
}