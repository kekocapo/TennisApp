using TennisApp.Domain.Enums;
using MatchType = TennisApp.Domain.Enums.MatchType;

namespace TennisApp.Domain
{
    public class Match : BaseEntity
    {
        public MatchType MatchType { get; private set; }
        public Guid RoundId { get; private set; }
        public Round Round { get; private set; }

        // For singles: Player IDs, for doubles: Team IDs (nullable depending on MatchType)
        public Guid? Player1Id { get; private set; }
        public Player? Player1 { get; private set; }

        public Guid? Player2Id { get; private set; }
        public Player? Player2 { get; private set; }

        public Guid? Team1Id { get; private set; }
        public Team? Team1 { get; private set; }

        public Guid? Team2Id { get; private set; }
        public Team? Team2 { get; private set; }

        // Nullable planned start date
        public DateTime? PlannedStartDate { get; private set; }

        // Result can be a complex type or just winner reference (null if no result yet)
        public Guid? WinnerPlayerId { get; private set; }
        public Player? WinnerPlayer { get; private set; }

        public Guid? WinnerTeamId { get; private set; }
        public Team? WinnerTeam { get; private set; }
        public bool IsPlaceholder { get; private set; } = false;
        public string? PlaceholderDescription { get; private set; }

        private Match() { } // EF

        // Factory methods to create matches explicitly
        public Match(Guid roundId, Guid player1Id, Guid? player2Id, bool isPlaceholder = false, string? placeholderDescription = null)
        {
            RoundId = roundId;
            Player1Id = player1Id;
            Player2Id = player2Id;
            IsPlaceholder = isPlaceholder;
            PlaceholderDescription = placeholderDescription;
            MatchType = MatchType.Singles;
        }

        public static Match CreateSingles(Guid roundId, Guid player1Id, Guid player2Id, bool isPlaceholder = false, string? placeholderDescription = null, DateTime? plannedStartDate = null)
        {
            return new Match
            {
                MatchType = MatchType.Singles,
                RoundId = roundId,
                Player1Id = player1Id,
                Player2Id = player2Id,
                PlannedStartDate = plannedStartDate,
                IsPlaceholder = isPlaceholder,
                PlaceholderDescription = placeholderDescription
            };
        }

        public static Match CreateDoubles(Guid roundId, Guid team1Id, Guid team2Id, bool isPlaceholder = false, string? placeholderDescription = null, DateTime? plannedStartDate = null)
        {
            return new Match
            {
                MatchType = MatchType.Doubles,
                RoundId = roundId,
                Team1Id = team1Id,
                Team2Id = team2Id,
                PlannedStartDate = plannedStartDate,
                IsPlaceholder = isPlaceholder,
                PlaceholderDescription = placeholderDescription
            };
        }

        // Methods to set the winner

        public void SetWinnerPlayer(Guid winnerPlayerId)
        {
            if (MatchType != MatchType.Singles)
                throw new InvalidOperationException("Match is not singles.");

            if (winnerPlayerId != Player1Id && winnerPlayerId != Player2Id)
                throw new InvalidOperationException("Winner must be one of the players.");

            WinnerPlayerId = winnerPlayerId;
        }

        public void SetWinnerTeam(Guid winnerTeamId)
        {
            if (MatchType != MatchType.Doubles)
                throw new InvalidOperationException("Match is not doubles.");

            if (winnerTeamId != Team1Id && winnerTeamId != Team2Id)
                throw new InvalidOperationException("Winner must be one of the teams.");

            WinnerTeamId = winnerTeamId;
        }

        // Optional: Method to set or update PlannedStartDate
        public void SetPlannedStartDate(DateTime? plannedStartDate)
        {
            PlannedStartDate = plannedStartDate;
        }
    }

}
