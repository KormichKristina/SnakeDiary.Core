
using API.Models.Commands;
using MediatR;

namespace API.Services.Files
{
    public class UploadFileHandler : IRequestHandler<UploadFileCommand>
    {
        private readonly IFileRepository fileRepository;
        public UploadFileHandler(IFileRepository fileRepository)
        {
            this.fileRepository =fileRepository;
        }
        public async Task Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            var meta = new Dictionary<string,string>{{"PetCardId", request.PetCardId.ToString()}};
            await fileRepository.UploadFile(request.FormFile,meta);
        }
    }
}