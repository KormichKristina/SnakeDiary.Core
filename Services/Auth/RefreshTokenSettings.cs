namespace API.Services.Auth
{
    public class RefreshTokenSettings
    {
        public RefreshTokenSettings(IConfiguration configuration)
        {
            Expires = TimeSpan.Parse(configuration["RefreshSettings:Expires"]!);
        }
        public TimeSpan Expires{get;set;}
    }
}