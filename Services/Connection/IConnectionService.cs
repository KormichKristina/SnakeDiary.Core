using System.Data;

namespace API.Services.Connection
{
    public interface IConnectionService<T> where T:IDbConnection
    {
        T GetConnection();
    }

}