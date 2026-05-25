
using API.Models.Entities;

namespace API.Services.Database
{
    public interface IUserRepository
    {
        Task<User> GetUserById(int id);
        Task AppendUser(User user);
        Task<User?> GetUserByEmailAndPassword(string email,string password);
        Task ChangeUserRefreshToken(int newId, string oldValue);
        Task<User> GetUserByRefreshToken(string token);
    }
}