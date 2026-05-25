
namespace API.Models.DTOs
{
    public record FileInfoResult(MemoryStream Stream, string ContentType, string Name);
}