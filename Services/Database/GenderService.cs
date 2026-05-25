
using API.Models.Commands;
using MediatR;

namespace API.Services.Database
{
    public class GenderService : IGenderService
    {
        private readonly IMediator mediator;
        private readonly ICommandFactory<CreateGenderCommand> genderFactory;
        public GenderService(IMediator mediator,ICommandFactory<CreateGenderCommand> genderFactory)
        {
            this.mediator=mediator;
            this.genderFactory=genderFactory;
        }
        public async Task FillGenderTable()
        {
            var commands = genderFactory.GetCreateCommands();
            foreach(var i in commands)
            {
                await mediator.Send(i);
            }
        }
    }
}