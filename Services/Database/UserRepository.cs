using System.Data;
using API.Exceptions.Custom;
using API.Models.Entities;
using API.Services.Connection;
using Dapper;
using Npgsql;

namespace API.Services.Database
{
    public class UserRepository : IUserRepository
    {
        private readonly NpgsqlConnection connection;
        public UserRepository(IConnectionService<NpgsqlConnection> connectionService)
        {
            connection = connectionService.GetConnection();
        }
        private static string AppendUserQuery()=>
            "INSERT INTO users (name,password_hash,email,refresh_tokens_id) VALUES (@Name, @PasswordHash, @Email, @RefreshTokensId) ON CONFLICT (email) DO NOTHING RETURNING id";
        public async Task AppendUser(User user)
        {
            var query = AppendUserQuery();
            int? id = await connection.QueryFirstOrDefaultAsync<int?>(query, user);
            if(id is null)
                throw new UserWithTheSameEmailExistException("Пользователь с таким Email уже существует");
            else
                user.Id = id!.Value;
        }

        private static string GetUserByIdQuery()=>
            "SELECT id as Id, name as Name, password_hash as PasswordHash, email as Email, refresh_tokens_id as RefreshTokensId FROM users WHERE id = @Id";
        public async Task<User> GetUserById(int id)
        {
            var query = GetUserByIdQuery();
            var user = await connection.QueryFirstAsync<User>(query, new {Id = id});
            return user;
        }

        private static string GetUserByEmailAndPasswordQuery()=>
            "SELECT id as Id, name as Name, password_hash as PasswordHash, email as Email, refresh_tokens_id as RefreshTokensId FROM users WHERE email = @Email";
        public async Task<User?> GetUserByEmailAndPassword(string email, string password)
        {
            var query = GetUserByEmailAndPasswordQuery();
            var user = await connection.QueryFirstOrDefaultAsync<User>(query, new {Email = email});

            if(user is null||!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new UserNotExistException("Неверные учетные данные");
            
            return user;
        }

        private static string ChangeUserRefreshTokenQuery()=>
            "UPDATE users SET refresh_tokens_id = @Id WHERE refresh_tokens_id = (SELECT id FROM refresh_tokens WHERE value = @Value)";
        public async Task ChangeUserRefreshToken(int newId, string oldValue)
        {
            var query = ChangeUserRefreshTokenQuery();
            await connection.ExecuteAsync(query, new {Id = newId, Value = oldValue});
        }
        private static string GetUserByRefreshTokenQuery()=>
            "SELECT users.id as Id, users.name as Name, users.password_hash as PasswordHash, users.email as Email, users.refresh_tokens_id as RefreshTokensId FROM users JOIN refresh_tokens ON refresh_tokens.id = users.refresh_tokens_id WHERE refresh_tokens.value = @Value";
        public async Task<User> GetUserByRefreshToken(string token)
        {
            var query = GetUserByRefreshTokenQuery();
            var user = await connection.QueryFirstAsync<User>(query, new {Value = token});
            return user;
        }
    }
}