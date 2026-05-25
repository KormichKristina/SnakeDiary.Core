
using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Query;
using API.Services.Files;
using MediatR;

namespace API.Services.Handlers
{
    public class FileHandler : IFileHandler
    {
        private readonly IMediator mediator;
        public FileHandler(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public async Task DeleteFile(string versionId)
        {
            var deleteCommand = new DeleteFileCommand{VersionId = versionId};
            await mediator.Send(deleteCommand);
        }

        public async Task<FileInfoResult> GetFileByVersionId(string versionId)
        {
            var query = new GetFileByVersionIdQuery{VersionId = versionId};
            var result = await mediator.Send(query);
            return result;
        }

        public async Task UploadFile(IFormFile file, int petCardId)
        {
            var uploadCommand = new UploadFileCommand{FormFile = file, PetCardId = petCardId};
            await mediator.Send(uploadCommand);
        }
    }
}