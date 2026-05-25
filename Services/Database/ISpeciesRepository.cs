using API.Models.Entities;

namespace API.Services.Database
{
    public interface ISpeciesRepository
    {
        Task AppendSpecies(Species species);
        Task<IEnumerable<Species>> GetAllSpecies();
    }

}