
using API.Models.Entities;
using API.Services.Database;

namespace API.Services.Background
{
    public class GenderInitializeService : IHostedService
    {

        private readonly IGenderService genderService;
        private readonly ISpeciesService speciesService;
        public GenderInitializeService(IGenderService genderService,ISpeciesService speciesService)
        {
            this.genderService=genderService;
            this.speciesService=speciesService;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await genderService.FillGenderTable();
            await speciesService.FillSpeciesTable();
        }

        public Task StopAsync(CancellationToken cancellationToken)=>Task.CompletedTask;
    }
}