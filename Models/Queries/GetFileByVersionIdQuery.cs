
using System.Windows.Input;
using API.Models.DTOs;
using API.Models.Entities;
using MediatR;

namespace API.Models.Query
{
    public record GetFileByVersionIdQuery : IRequest<FileInfoResult>
    {
        public string VersionId{get;set;} = null!;
    }
}