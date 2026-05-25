
using API.Models.DTOs;
using API.Models.Entities;
using API.Services.Connection;
using Dapper;
using Npgsql;

namespace API.Services.Database
{
    public class PetRepository : IPetRepository
    {
        private readonly NpgsqlConnection connection;
        public PetRepository(IConnectionService<NpgsqlConnection> connectionService)
        {
            connection = connectionService.GetConnection();
        }

        private static string AppendPetInfoQuery()=>
            "INSERT INTO pet_info (when_born, name, morph, species, age, genders_id)" 
            + " VALUES (@WhenBorn, @Name, @Morph, @Species, @Age, (SELECT id FROM genders WHERE genders.name = @Gender)) RETURNING pet_info.id";
        private static string AppendPetCardQuery()=>
            "INSERT INTO pet_cards (created, last_feed, last_shift, users_id, pet_info_id)" 
            + " VALUES (@CardCreated, @LastFeed, @LastShift, @UsersId, @PetInfoId)";
        public async Task AppendPet(PetFullInfo petFullInfo)
        {
            int id =await connection.QueryFirstAsync<int>(AppendPetInfoQuery(),petFullInfo);
            await connection.ExecuteAsync(AppendPetCardQuery(), 
                new {
                    petFullInfo.CardCreated, 
                    petFullInfo.LastFeed, 
                    petFullInfo.LastShift, 
                    petFullInfo.UsersId, 
                    PetInfoId = id
                });
        }
        private static string DeletePetInfoQuery()=>
            "DELETE FROM pet_info WHERE pet_info.id = (SELECT pet_cards.pet_info_id FROM pet_cards WHERE pet_cards.id = @Id)";
        private static string DeletePetCardQuery()=>
            "DELETE FROM pet_cards WHERE pet_cards.id = @Id";
        public async Task DeletePet(int id)
        {
            await connection.ExecuteAsync(DeletePetCardQuery(), new {Id = id});
            await connection.ExecuteAsync(DeletePetInfoQuery(), new {Id = id});
        }

        private static string GetPetByIdQuery()=>
            "SELECT pet_cards.id AS Id, pet_cards.created AS CardCreated, pet_cards.last_feed AS LastFeed, pet_cards.last_shift AS LastShift, pet_cards.users_id AS UsersId," 
            + "pet_info.when_born AS WhenBorn, pet_info.name AS Name, pet_info.morph AS Morph, pet_info.species AS Species, pet_info.age AS Age, genders.name AS Gender "
            + "FROM pet_cards JOIN pet_info ON pet_info.id = pet_cards.pet_info_id JOIN genders ON pet_info.genders_id = genders.id WHERE pet_cards.id = @Id";
        public async Task<PetFullInfo> GetPetById(int id)
        {
            var query = GetPetByIdQuery();
            var result = await connection.QueryFirstAsync<PetFullInfo>(query, new {Id = id});
            return result;
        }

        private static string GetPetsQuery()=>
            "SELECT pet_cards.id AS Id, pet_cards.created AS CardCreated, pet_cards.last_feed AS LastFeed, pet_cards.last_shift AS LastShift, pet_cards.users_id AS UsersId," 
            + "pet_info.when_born AS WhenBorn, pet_info.name AS Name, pet_info.morph AS Morph, pet_info.species AS Species, pet_info.age AS Age, genders.name AS Gender "
            + "FROM pet_cards JOIN pet_info ON pet_info.id = pet_cards.pet_info_id JOIN genders ON pet_info.genders_id = genders.id ";
        public async Task<IEnumerable<PetFullInfo>> GetPets()
        {
            var query = GetPetsQuery();
            var result = await connection.QueryAsync<PetFullInfo>(query);
            return result;
        }

        private static string UpdatePetInfoQuery()=>
            "UPDATE pet_info SET when_born = @WhenBorn, name = @Name, morph = @Morph, species = @Species, age = @Age, genders_id = (SELECT id FROM genders WHERE genders.name = @Gender) WHERE id = @Id";
        public async Task UpdatePetInfo(PetInfo petInfo)
        {
            await connection.ExecuteAsync(UpdatePetInfoQuery(), petInfo);
        }
        private static string UpdateLastFeedQuery()=>
            "UPDATE pet_cards SET last_feed = @LastFeed WHERE id = @Id";
        public async Task UpdateLastFeed(int id, DateTime lastFeed)
        {
            await connection.ExecuteAsync(UpdateLastFeedQuery(), new {Id = id, LastFeed = lastFeed});
        }

        private static string UpdateLastShiftQuery()=>
            "UPDATE pet_cards SET last_shift = @LastShift WHERE id = @Id";
        public async Task UpdateLastShift(int id, DateTime lastShift)
        {
            await connection.ExecuteAsync(UpdateLastShiftQuery(), new {Id = id, LastShift = lastShift});
        }
    }
}