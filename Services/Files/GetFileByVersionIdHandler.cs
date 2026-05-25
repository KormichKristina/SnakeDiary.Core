using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Query;
using MediatR;

namespace API.Services.Files
{
    public class GetFileByVersionIdHandler : IRequestHandler<GetFileByVersionIdQuery,FileInfoResult>
    {
        private readonly IFileRepository fileRepository;
        public GetFileByVersionIdHandler(IFileRepository fileRepository)
        {
            this.fileRepository =fileRepository;
        }

        public async Task<FileInfoResult> Handle(GetFileByVersionIdQuery request, CancellationToken cancellationToken)
        {
            var result = await fileRepository.GetFileByVersionId(request.VersionId);
            return result;
        }
    }
}