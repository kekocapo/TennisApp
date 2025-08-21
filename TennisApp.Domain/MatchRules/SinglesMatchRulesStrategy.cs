using MatchType = TennisApp.Domain.Enums.MatchType;

namespace TennisApp.Domain.MatchRules
{
    public class SinglesMatchRulesStrategy : IMatchRulesStrategy
    {
        public void ValidateMatch(Match match)
        {
            if (match.MatchType != MatchType.Singles)
                throw new InvalidOperationException("Match is not singles.");

            if (!match.Player1Id.HasValue || !match.Player2Id.HasValue)
                throw new InvalidOperationException("Both players must be assigned.");
        }

        public void SetWinner(Match match, Guid winnerId)
        {
            match.SetWinnerPlayer(winnerId);
        }
    }
}
