namespace API.Models.Entities
{
    public class PetCard
    {
        public int Id{get;set;}
        public DateTime Created{get;set;}
        public DateTime LastFeed{get;set;}
        public DateTime LastShift{get;set;}
        public int UsersId{get;set;}
        public int PetInfoId{get;set;}
    }
}