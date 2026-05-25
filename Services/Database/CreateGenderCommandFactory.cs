using API.Models.Commands;
using API.Models.Entities;

namespace API.Services.Database
{
    public class CreateGenderCommandFactory : ICommandFactory<CreateGenderCommand>
    {
        public IEnumerable<CreateGenderCommand> GetCreateCommands()
        {
            var genders = new List<CreateGenderCommand>()
            {
                new CreateGenderCommand{Name = "male"},
                new CreateGenderCommand{Name = "female"}
            };
            return genders;
        }
    }

}