using MediatR;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain.Exceptions;
using TennisApp.Domain.MatchRules;
namespace TennisApp.Application.Handlers.Matches
{
    public class SetMatchWinnerCommandHandler : IRequestHandler<SetMatchWinnerCommand>
    {
        private readonly IMatchRepository _matchRepository;

        public SetMatchWinnerCommandHandler(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }

        public async Task<Unit> Handle(SetMatchWinnerCommand request, CancellationToken cancellationToken)
        {
            var match = await _matchRepository.GetByIdAsync(request.MatchId, cancellationToken);
            if (match == null)
                throw new NotFoundException("Match not found.");

            var strategy = MatchRulesStrategyFactory.GetStrategy(match.MatchType);

            strategy.ValidateMatch(match);

            // Sets winner via strategy, with validation
            strategy.SetWinner(match, request.WinnerId);

            await _matchRepository.UpdateAsync(match, cancellationToken);

            return Unit.Value;
        }
    }

}
