
using API.Models.Entities;
using API.Services.Connection;
using Dapper;
using Npgsql;

namespace API.Services.Database
{
    public class GenderRepository : IGenderRepository
    {

        private readonly NpgsqlConnection connection;   
        public GenderRepository(IConnectionService<NpgsqlConnection> connectionService)
        {
            connection = connectionService.GetConnection();
        }

        private static string AppendGenderQuery()=>
            "INSERT INTO genders (name) VALUES (@Name) ON CONFLICT (name) DO NOTHING";
        public async Task AppendGender(Gender gender)
        {
            var query = AppendGenderQuery();
            await connection.ExecuteAsync(query, gender);
        }

        private static string GetGendersQuery()=>
            "SELECT name as Name FROM genders";
        public async Task<IEnumerable<Gender>> GetGenders()
        {
            var query = GetGendersQuery();
            var result = await connection.QueryAsync<Gender>(query);
            return result;
        }
    }
}