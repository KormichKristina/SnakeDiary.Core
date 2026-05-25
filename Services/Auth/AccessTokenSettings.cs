
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace API.Services.Auth
{
    public class AccessTokenSettings
    {
        public AccessTokenSettings(IConfiguration configuration)
        {
            
            Expires = TimeSpan.Parse(configuration["AccessSettings:Expires"]!);

            Audience = configuration["AccessSettings:Audience"]!;
            Issuer = configuration["AccessSettings:Issuer"]!;
            SecurityKey = "supersupersupersupersupersuperkey";
            
        }
        public TimeSpan Expires{get;set;}
        public string Audience{get;set;} = null!;
        public string Issuer{get;set;} = null!;
        public string SecurityKey{get;set;} = null!;
        public SymmetricSecurityKey GetSymmetricSecurityKey()
            => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecurityKey));
    }
}