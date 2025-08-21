namespace TennisApp.Domain.MatchRules
{
    public interface IMatchRulesStrategy
    {
        void ValidateMatch(Match match);
        void SetWinner(Match match, Guid winnerId);
    }
}
