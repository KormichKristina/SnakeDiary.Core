using MediatR;

namespace API.Models.Commands
{
    public record UploadFileCommand:IRequest
    {
        public IFormFile FormFile{get;set;} = null!;
        public int PetCardId{get;set;}

    }
}