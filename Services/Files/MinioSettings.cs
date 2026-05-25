
namespace API.Services.Files
{
    public class MinioSettings
    {
        public MinioSettings(IConfiguration configuration)
        {
            AccessKey = configuration["Minio:AccessKey"]!;
            SecretKey = configuration["Minio:SecretKey"]!;
            Endpoint = configuration["Minio:Endpoint"]!;
        }
        public string AccessKey{get;set;} = null!;
        public string SecretKey{get;set;} = null!;
        public string Endpoint{get;set;} = null!;
        public bool UseSSL{get;set;}
    }
}