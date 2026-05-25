using API.Models.Commands;
using API.Services.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController, Route("api/files")]
    public class FilesController : ControllerBase
    {
        private readonly IFileHandler fileHandler;
        public FilesController(IFileHandler fileHandler)
        {
            this.fileHandler = fileHandler;
        }

        [HttpGet("{versionId}")]
        public async Task<IResult> GetFile(string versionId)
        {
            var result = await fileHandler.GetFileByVersionId(versionId);
            return Results.File(result.Stream,result.ContentType);
        }

        [HttpPost("add/{petCardId:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IResult> AppendFile(IFormFile file, [FromRoute] int petCardId)
        {
            await fileHandler.UploadFile(file, petCardId);
            return Results.Ok();
        }

        [HttpDelete("delete/{versionId}")]
        public async Task<IResult> DeleteFile(string versionId)
        {
            await fileHandler.DeleteFile(versionId);
            return Results.Ok();
        }
    }
}