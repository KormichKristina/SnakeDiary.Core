using System.Data;
using Dapper;
using Npgsql;

namespace API.Services.Connection
{
    public class NpgsqlConnectionService : IConnectionService<NpgsqlConnection>
    {
        private readonly string connectionString = "";
        public NpgsqlConnectionService()=> connectionString = "Host=localhost;Port=5432;Database=my-db;Username=admin;Password=password123";
        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }

}