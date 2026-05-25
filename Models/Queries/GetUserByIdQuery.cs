using System.Windows.Input;
using API.Models.DTOs;
using API.Models.Entities;
using MediatR;

namespace API.Models.Query
{
    public record GetUserByIdQuery : IRequest<User>
    {
        public int Id{get;set;}
    }
}