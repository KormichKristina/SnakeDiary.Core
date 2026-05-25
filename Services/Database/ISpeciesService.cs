using API.Models.Entities;

namespace API.Services.Database
{
    public interface ISpeciesService
    {
        Task FillSpeciesTable();
    }

}