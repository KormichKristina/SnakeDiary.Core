using API.Models.Entities;
using API.Services.Connection;
using Dapper;
using Npgsql;

namespace API.Services.Database
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly NpgsqlConnection connection;
        public RefreshTokenRepository(IConnectionService<NpgsqlConnection> connectionService)
        {
            connection = connectionService.GetConnection();
        }
        private static string AppendRefreshTokenQuery()=>
            "INSERT INTO refresh_tokens (value, expires) VALUES (@Value, @Expires) RETURNING id";
        public async Task AppendRefreshToken(RefreshToken refreshToken)
        {
            var query = AppendRefreshTokenQuery();
            int id =await connection.QueryFirstAsync<int>(query, refreshToken);
            refreshToken.Id = id;
        }

        private static string GetRefreshTokenByUserIdQuery()=>
            "SELECT id as Id, value as Value, expires as Expires FROM refresh_tokens WHERE id = (SELECT refresh_tokens_id FROM users WHERE id = @userId)";
        public async Task<RefreshToken> GetRefreshTokenByUserId(int userId)
        {
            var query = GetRefreshTokenByUserIdQuery();
            RefreshToken token =await connection.QueryFirstAsync<RefreshToken>(query, new {UserId = userId});
            return token;
        }

        private static string RemoveRefreshTokenByValueQuery()=>
            "DELETE FROM refresh_tokens WHERE refresh_tokens.value = @Value";

        public async Task RemoveRefreshTokenByValue(string value)
        {
            var query = RemoveRefreshTokenByValueQuery();
            await connection.ExecuteAsync(query, new {Value = value});
        }
    }
}