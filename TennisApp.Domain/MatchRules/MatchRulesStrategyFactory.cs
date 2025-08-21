
using MatchType = TennisApp.Domain.Enums.MatchType;

namespace TennisApp.Domain.MatchRules
{
    public class MatchRulesStrategyFactory
    {
        public static IMatchRulesStrategy GetStrategy(MatchType matchType)
        {
            return matchType switch
            {
                MatchType.Singles => new SinglesMatchRulesStrategy(),
                MatchType.Doubles => new DoublesMatchRulesStrategy(),
                _ => throw new ArgumentException("Unsupported match type")
            };
        }
    }
}
