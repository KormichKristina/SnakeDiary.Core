
using API.Models.Entities;

namespace API.Services.Database
{
    public interface IGenderRepository
    {
        Task<IEnumerable<Gender>> GetGenders();
        Task AppendGender(Gender gender);
    }
}