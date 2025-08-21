using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TennisApp.Application.Commands.Tournaments;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Queries;

namespace TennisApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TournamentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TournamentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new tournament.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTournamentDto dto)
        {
            var id = await _mediator.Send(new CreateTournamentCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        /// <summary>
        /// Gets a tournament by its ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var tournament = await _mediator.Send(new GetTournamentByIdQuery(id));
            return tournament == null ? NotFound() : Ok(tournament);
        }

        /// <summary>
        /// Gets all tournaments.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tournaments = await _mediator.Send(new GetAllTournamentsQuery());
            return Ok(tournaments);
        }

        /// <summary>
        /// Updates an existing tournament.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTournamentDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            await _mediator.Send(new UpdateTournamentCommand(dto));
            return NoContent();
        }

        /// <summary>
        /// Deletes a tournament by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteTournamentCommand(id));
            return NoContent();
        }

        /// <summary>
        /// Registers a player to a tournament.
        /// </summary>
        [HttpPost("{tournamentId}/register")]
        public async Task<IActionResult> Register(Guid tournamentId, [FromBody] Guid playerId)
        {
            var command = new RegisterToTournamentCommand(tournamentId, playerId);
            var registrationId = await _mediator.Send(command);
            return Ok(new { RegistrationId = registrationId });
        }
    }


}
