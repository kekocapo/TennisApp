using MediatR;
using Microsoft.AspNetCore.Mvc;
using TennisApp.Application.Commands.Registrations;

namespace TennisApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RegistrationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Updates the seed of a player in a specific tournament.
        /// </summary>
        [HttpPut("{tournamentId}/{playerId}/seed")]
        public async Task<IActionResult> UpdateSeed(Guid tournamentId, Guid playerId, [FromBody] int seed)
        {
            await _mediator.Send(new UpdateSeedCommand(tournamentId, playerId, seed));
            return NoContent();
        }
    }
    
}
