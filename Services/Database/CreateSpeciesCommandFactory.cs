
using API.Models.Commands;

namespace API.Services.Database
{
    public class CreateSpeciesCommandFactory : ICommandFactory<CreateSpeciesCommand>
    {
        public IEnumerable<CreateSpeciesCommand> GetCreateCommands()
        {
            var commands = new List<CreateSpeciesCommand>()
            {
                new CreateSpeciesCommand{Name = "Corn snake", AboutInfo="", FeedInfo="", ShiftInfo="", ImgUrl=""},
                new CreateSpeciesCommand{Name = "Milk snake", AboutInfo="", FeedInfo="", ShiftInfo="", ImgUrl=""},
                new CreateSpeciesCommand{Name = "Ball python", AboutInfo="", FeedInfo="", ShiftInfo="", ImgUrl=""},
            };
            return commands;
        }
    }

}