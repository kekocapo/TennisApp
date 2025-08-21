using MediatR;

namespace TennisApp.Application.Commands.Matches
{
    public class UpdatePlannedStartDateCommand : IRequest
    {
        public Guid MatchId { get; set; }
        public DateTime? PlannedStartDate { get; set; }

        public UpdatePlannedStartDateCommand(Guid matchId, DateTime? plannedStartDate)
        {
            MatchId = matchId;
            PlannedStartDate = plannedStartDate;    
        }
    }
}
