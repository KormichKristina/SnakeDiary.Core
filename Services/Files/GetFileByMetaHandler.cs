using API.Models.Commands;
using API.Models.DTOs;
using API.Models.Query;
using MediatR;

namespace API.Services.Files
{
    public class GetFileByMetaHandler : IRequestHandler<GetFileByMetaQuery, FileInfoResult>
    {
        private readonly IFileRepository fileRepository;
        public GetFileByMetaHandler(IFileRepository fileRepository)
        {
            this.fileRepository =fileRepository;
        }

        public async Task<FileInfoResult> Handle(GetFileByMetaQuery request, CancellationToken cancellationToken)
        {
            var result = await fileRepository.GetFileByMeta(request.Meta);
            return result;
        }
    }
}