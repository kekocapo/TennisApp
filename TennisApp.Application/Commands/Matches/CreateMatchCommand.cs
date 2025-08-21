using MediatR;

namespace TennisApp.Application.Commands.Matches
{
    public class CreateMatchCommand : IRequest<Guid>
    {
        public Guid RoundId { get; set; }
        public TennisApp.Domain.Enums.MatchType MatchType { get; set; }

        // For singles
        public Guid? Player1Id { get; set; }
        public Guid? Player2Id { get; set; }

        // For doubles
        public Guid? Team1Id { get; set; }
        public Guid? Team2Id { get; set; }

        public DateTime? PlannedStartDate { get; set; }
    }

}
