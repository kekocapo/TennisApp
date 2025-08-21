using MediatR;

namespace TennisApp.Application.Contracts.Dtos
{
    public class SetMatchWinnerCommand : IRequest
    {
        public Guid MatchId { get; set; }
        public Guid WinnerId { get; set; } // Could be PlayerId or TeamId depending on match type
    }

}
