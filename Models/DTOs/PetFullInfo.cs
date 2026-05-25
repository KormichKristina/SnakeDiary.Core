
using API.Models.Entities;

namespace API.Models.DTOs
{
    public record PetFullInfo
    {
        public int Id{get;set;}
        public DateTime CardCreated{get;set;}
        public DateTime LastFeed{get;set;}
        public DateTime LastShift{get;set;}
        public int UsersId{get;set;}
        public DateTime WhenBorn{get;set;}
        public string Name{get;set;} = null!;
        public string Morph{get;set;} = null!;
        public int Age{get;set;}
        public string Gender{get;set;} = null!;
        public string Species{get;set;} = null!;

    }
}