namespace API.Models.Entities
{
    public class PetInfo
    {
        public int Id{get;set;}
        public DateTime WhenBorn{get;set;}
        public string Name{get;set;} = null!;
        public string Morph{get;set;} = null!;
        public string Species{get;set;} = null!;
        public int Age{get;set;}
        public string Gender{get;set;} = null!;
    }
}