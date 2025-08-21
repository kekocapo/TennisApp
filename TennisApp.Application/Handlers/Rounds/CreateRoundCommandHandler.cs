using MediatR;
using TennisApp.Application.Commands.Rounds;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Contracts.Services;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Rounds
{
    public class CreateRoundCommandHandler : IRequestHandler<CreateRoundCommand, CreateRoundResultDto>
    {
        private readonly IRegistrationRepository _registrationRepository;
        private readonly IRoundRepository _roundRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IMatchScheduler _matchScheduler;

        public CreateRoundCommandHandler(
            IRegistrationRepository registrationRepository,
            IRoundRepository roundRepository,
            IMatchRepository matchRepository,
            IMatchScheduler matchScheduler)
        {
            _registrationRepository = registrationRepository;
            _roundRepository = roundRepository;
            _matchRepository = matchRepository;
            _matchScheduler = matchScheduler;
        }

        public async Task<CreateRoundResultDto> Handle(CreateRoundCommand request, CancellationToken cancellationToken)
        {
            var registrations = await _registrationRepository
                .GetByTournamentIdAsync(request.TournamentId, cancellationToken);

            if (!registrations.Any())
                throw new InvalidOperationException("No players registered for this tournament.");

            var round = new Round(request.TournamentId, "", request.RoundNumber, request.RoundType);
            await _roundRepository.AddAsync(round, cancellationToken);

            var matches = _matchScheduler.ScheduleMatchesForRound(round, registrations);

            foreach (var match in matches)
                await _matchRepository.AddAsync(match, cancellationToken);

            return new CreateRoundResultDto
            {
                TournamentId = request.TournamentId,
                RoundNumber = request.RoundNumber,
                Matches = matches.Select(m => new MatchDto
                {
                    MatchId = m.Id,
                    Player1Id = m.Player1Id,
                    Player2Id = m.Player2Id,
                    IsPlaceholder = m.IsPlaceholder,
                    PlaceholderDescription = m.PlaceholderDescription
                }).ToList()
            };
        }
    }

}
