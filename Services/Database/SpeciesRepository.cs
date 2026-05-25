using API.Models.Entities;
using API.Services.Connection;
using Dapper;
using Npgsql;

namespace API.Services.Database
{
    public class SpeciesRepository : ISpeciesRepository
    {
        private readonly NpgsqlConnection connection;
        public SpeciesRepository(IConnectionService<NpgsqlConnection> connectionService)
        {
            connection = connectionService.GetConnection();
        }
        private static string AppendSpeciesQuery()=>
            "INSERT INTO snake_type_info (name, shift_info, feed_info, about_info, img_url) VALUES (@Name, @ShiftInfo, @FeedInfo, @AboutInfo, @ImgUrl) ON CONFLICT (name) DO NOTHING";
        public async Task AppendSpecies(Species species)
        {
            var query = AppendSpeciesQuery();
            await connection.ExecuteAsync(query,species);
        }
        private static string GetSpeciesQuery()=>
            "SELECT name as Name, shift_info as ShiftInfo, feed_info as FeedInfo, about_info as AboutInfo, img_url as ImgUrl FROM snake_type_info";
        public async Task<IEnumerable<Species>> GetAllSpecies()
        {
            var query = GetSpeciesQuery();
            var result = await connection.QueryAsync<Species>(query);
            return result;
        }
    }

}