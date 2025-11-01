using MediatR;
using Microsoft.AspNetCore.Mvc;
using TennisApp.Application.Commands.Matches;
using TennisApp.Application.Contracts.Dtos; // Assuming you have MatchDto here

namespace TennisApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MatchesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new match (singles or doubles) within a specified round.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Guid>> CreateMatch(CreateMatchCommand command)
        {
            var matchId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetMatchById), new { id = matchId }, matchId);
        }

        /// <summary>
        /// Sets the winner of a match by providing the match ID and the winner's player or team ID.
        /// </summary>
        [HttpPut("{matchId}/winner")]
        public async Task<ActionResult> SetWinner(Guid matchId, [FromBody] Guid winnerId)
        {
            await _mediator.Send(new Application.Commands.Matches.SetMatchWinnerCommand(matchId, winnerId));
            return NoContent();
        }

        /// <summary>
        /// Updates the planned start date of a match.
        /// </summary>
        [HttpPut("{matchId}/plannedstart")]
        public async Task<ActionResult> UpdatePlannedStart(Guid matchId, [FromBody] DateTime newStartDate)
        {
            await _mediator.Send(new UpdatePlannedStartDateCommand(matchId, newStartDate));
            return NoContent();
        }

        /// <summary>
        /// Gets match details by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<MatchDto>> GetMatchById(Guid id)
        {
            //var match = await _mediator.Send(new GetMatchByIdQuery(id));
            //if (match == null) return NotFound();
            //return match;
            throw new NotImplementedException();
        }
    }
}
