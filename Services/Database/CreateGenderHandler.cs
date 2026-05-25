
using API.Models.Commands;
using API.Models.Entities;
using MediatR;

namespace API.Services.Database
{
    public class CreateGenderHandler : IRequestHandler<CreateGenderCommand>
    {
        private readonly IGenderRepository genderRepository;
        public CreateGenderHandler(IGenderRepository genderRepository)
        {
            this.genderRepository=genderRepository;
        }
        public async Task Handle(CreateGenderCommand request, CancellationToken cancellationToken)
        {
            await genderRepository.AppendGender(new Gender{Name = request.Name});
        }
    }
}