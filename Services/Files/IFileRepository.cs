using Minio;
using API.Models.DTOs;

namespace API.Services.Files
{
    public interface IFileRepository
    {
        Task UploadFile(IFormFile file, Dictionary<string,string> meta);
        Task<FileInfoResult> GetFileByVersionId(string versionId);
        Task DeleteFile(string versionId);
        Task<FileInfoResult> GetFileByMeta(Dictionary<string,string> meta);
    }
}