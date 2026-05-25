
namespace API.Models.Entities
{
    public class Species
    {
        public int Id{get;set;}
        public string Name{get;set;} = null!;
        public string ShiftInfo{get;set;} = null!;
        public string FeedInfo{get;set;} = null!;
        public string AboutInfo{get;set;} = null!;
        public string ImgUrl{get;set;} = null!;
    }
}