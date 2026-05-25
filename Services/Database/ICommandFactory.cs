
using API.Models.Commands;
using API.Models.Entities;

namespace API.Services.Database
{
    public interface ICommandFactory<T>
    {
        IEnumerable<T> GetCreateCommands();
    }

}