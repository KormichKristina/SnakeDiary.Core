
using API.Models.DTOs;

namespace API.Services.Handlers
{
    public interface IFileHandler
    {
        Task<FileInfoResult> GetFileByVersionId(string versionId);
        Task UploadFile(IFormFile file,int petCardId);
        Task DeleteFile(string versionId);
    }
}