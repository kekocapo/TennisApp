using MediatR;

namespace TennisApp.Application.Commands.Matches
{
    public class SetMatchWinnerCommand : IRequest
    {
        public Guid MatchId { get; set; }
        public Guid WinnerId { get; set; } // Could be PlayerId or TeamId depending on match type

        public SetMatchWinnerCommand(Guid matchId, Guid winnerId)
        {
            MatchId = matchId;
            WinnerId = winnerId;
        }
    }

}
