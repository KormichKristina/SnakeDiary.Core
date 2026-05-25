
using System.Windows.Input;
using API.Models.DTOs;
using API.Models.Entities;
using MediatR;

namespace API.Models.Query
{
    public record GetPetByIdQuery : IRequest<PetFullInfo>
    {
        public int Id{get;set;}
    }
}