namespace API.Models.Entities
{
    public class RefreshToken
    {
        public int Id{get;set;}
        public string Value{get;set;} = null!;
        public DateTime Expires{get;set;}
    }
}