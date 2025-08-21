using MediatR;
using TennisApp.Application.Commands.Matches;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Domain.Exceptions;

namespace TennisApp.Application.Handlers.Matches
{
    public class UpdatePlannedStartDateCommandHandler : IRequestHandler<UpdatePlannedStartDateCommand>
    {
        private readonly IMatchRepository _matchRepository;

        public UpdatePlannedStartDateCommandHandler(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }

        public async Task<Unit> Handle(UpdatePlannedStartDateCommand request, CancellationToken cancellationToken)
        {
            var match = await _matchRepository.GetByIdAsync(request.MatchId, cancellationToken);
            if (match == null)
                throw new NotFoundException("Match not found.");

            match.SetPlannedStartDate(request.PlannedStartDate);

            await _matchRepository.UpdateAsync(match, cancellationToken);

            return Unit.Value;
        }
    }

}
