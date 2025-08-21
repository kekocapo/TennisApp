using TennisApp.Domain.Enums;
using MatchType = TennisApp.Domain.Enums.MatchType;

namespace TennisApp.Domain.MatchRules
{
    public class DoublesMatchRulesStrategy : IMatchRulesStrategy
    {
        public void ValidateMatch(Match match)
        {
            if (match.MatchType != MatchType.Doubles)
                throw new InvalidOperationException("Match is not doubles.");

            if (!match.Team1Id.HasValue || !match.Team2Id.HasValue)
                throw new InvalidOperationException("Both teams must be assigned.");
        }

        public void SetWinner(Match match, Guid winnerId)
        {
            match.SetWinnerTeam(winnerId);
        }
    }
}
