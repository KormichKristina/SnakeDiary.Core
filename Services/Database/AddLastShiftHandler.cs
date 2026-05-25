using API.Models.Commands;
using API.Models.Entities;
using MediatR;

namespace API.Services.Database
{
    public class AddLastShiftHandler : IRequestHandler<AddLastShiftCommand>
    {
        private readonly IPetRepository petRepository;
        public AddLastShiftHandler(IPetRepository petRepository)
        {
            this.petRepository=petRepository;
        }

        public async Task Handle(AddLastShiftCommand request, CancellationToken cancellationToken)
        {
            
            await petRepository.UpdateLastShift(request.Id, request.LastShift);
        }
    }
}