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
        public async Task<ActionResult<Guid>> Create([FromBody] CreateTournamentDto dto)
        {
            var id = await _mediator.Send(new CreateTournamentCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        /// <summary>
        /// Gets a tournament by its ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TournamentDto>> GetById(Guid id)
        {
            var tournament = await _mediator.Send(new GetTournamentByIdQuery(id));
            if (tournament == null) return NotFound();
            return tournament;
        }

        /// <summary>
        /// Gets all tournaments.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TournamentDto>>> GetAll()
        {
            var tournaments = await _mediator.Send(new GetAllTournamentsQuery());
            return Ok(tournaments);
        }

        /// <summary>
        /// Updates an existing tournament.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateTournamentDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            await _mediator.Send(new UpdateTournamentCommand(dto));
            return NoContent();
        }

        /// <summary>
        /// Deletes a tournament by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteTournamentCommand(id));
            return NoContent();
        }

        /// <summary>
        /// Registers a player to a tournament.
        /// </summary>
        [HttpPost("{tournamentId}/register")]
        public async Task<ActionResult<Guid>> Register(Guid tournamentId, [FromBody] Guid playerId)
        {
            var registrationId = await _mediator.Send(new RegisterToTournamentCommand(tournamentId, playerId));
            return Ok(registrationId);
        }

        /// <summary>
        /// Gets all registrations for a specific tournament.
        /// </summary>
        [HttpGet("{tournamentId}/registrations")]
        public async Task<ActionResult<IEnumerable<TournamentRegistrationDto>>> GetRegistrations(Guid tournamentId)
        {
            var players = await _mediator.Send(new GetTournamentRegistrationsQuery(tournamentId));
            if (players == null || !players.Any()) return NotFound();
            return Ok(players);
        }

        /// <summary>
        /// Gets all players available to register for a specific tournament.
        /// </summary>
        [HttpGet("{tournamentId}/available-players")]
        public async Task<ActionResult<IEnumerable<PlayerDto>>> GetAvailablePlayers(Guid tournamentId)
        {
            var players = await _mediator.Send(new GetAvailablePlayersForTournamentQuery(tournamentId));
            return Ok(players);
        }

        [HttpPost("{tournamentId}/updateSeeds")]
        public async Task<IActionResult> UpdateSeeds(Guid tournamentId, [FromBody] List<PlayerSeedDto> players)
        {
            await _mediator.Send(new UpdateTournamentSeedsCommand(tournamentId, players));
            return NoContent(); 
        }

    }
}
