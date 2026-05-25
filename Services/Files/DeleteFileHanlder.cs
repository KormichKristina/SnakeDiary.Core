
using API.Models.Commands;
using MediatR;

namespace API.Services.Files
{
    public class DeleteFileHandler : IRequestHandler<DeleteFileCommand>
    {
        private readonly IFileRepository fileRepository;
        public DeleteFileHandler(IFileRepository fileRepository)
        {
            this.fileRepository =fileRepository;
        }
        public async Task Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            await fileRepository.DeleteFile(request.VersionId);
        }
    }
}