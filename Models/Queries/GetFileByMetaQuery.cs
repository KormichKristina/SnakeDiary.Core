using System.Windows.Input;
using API.Models.DTOs;
using API.Models.Entities;
using MediatR;

namespace API.Models.Query
{
    public record GetFileByMetaQuery : IRequest<FileInfoResult>
    {
        public Dictionary<string,string> Meta{get;set;} = null!;
    }
}