
using API.Models.Commands;
using API.Models.Query;
using API.Services.Handlers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController, Route("api/pet")]
    public class PetController : ControllerBase
    {
        private readonly IPetHandler petHandler;
        public PetController(IPetHandler petHandler)
        {
            this.petHandler=petHandler;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetPets()
        {
            var pets = await petHandler.GetPets();
            return Ok(pets);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AppendPet([FromBody] CreatePetCommand command)
        {
            await petHandler.AppendPet(command);
            return Ok();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPetById(int id)
        {
            var pet = await petHandler.GetPetById(id);
            return Ok(pet);
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePet([FromBody] UpdatePetCommand command)
        {
            await petHandler.UpdatePet(command);
            return Ok();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePet(int id)
        {
            await petHandler.DeletePet(id);
            return Ok();
        }

        [HttpPut("update/last-feed")]
        public async Task<IActionResult> UpdateLastFeed([FromBody] AddLastFeedCommand command)
        {
            await petHandler.AddLastFeed(command);
            return Ok();
        }

        [HttpPut("update/last-shift")]
        public async Task<IActionResult> UpdateLastShift([FromBody] AddLastShiftCommand command)
        {
            await petHandler.AddLastShift(command);
            return Ok();
        }
    }
}