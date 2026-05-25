using MediatR;

namespace API.Models.Commands
{
    public record DeleteFileCommand:IRequest
    {
        public string VersionId{get;set;} = null!;

    }
}