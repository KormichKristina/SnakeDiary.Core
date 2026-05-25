using API.Models.Commands;
using API.Models.Entities;
using MediatR;

namespace API.Services.Database
{
    public class SpeciesService : ISpeciesService
    {
        private readonly ICommandFactory<CreateSpeciesCommand> commandFactory;
        private readonly IMediator mediator;
        public SpeciesService(ICommandFactory<CreateSpeciesCommand> commandFactory,IMediator mediator)
        {
            this.commandFactory = commandFactory;
            this.mediator=mediator;
        }
        public async Task FillSpeciesTable()
        {
            var commands = commandFactory.GetCreateCommands();
            foreach(var i in commands)
                await mediator.Send(i);
        }
    }

}