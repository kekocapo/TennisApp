using MediatR;
using TennisApp.Application.Commands.Tournaments;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class RegisterToTournamentCommandHandler
      : IRequestHandler<RegisterToTournamentCommand, Guid>
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IRegistrationRepository _registrationRepository;

        public RegisterToTournamentCommandHandler(
            IPlayerRepository playerRepository,
            ITournamentRepository tournamentRepository,
            IRegistrationRepository registrationRepository)
        {
            _playerRepository = playerRepository;
            _tournamentRepository = tournamentRepository;
            _registrationRepository = registrationRepository;
        }

        public async Task<Guid> Handle(RegisterToTournamentCommand request, CancellationToken cancellationToken)
        {
            var tournament = await _tournamentRepository.GetByIdAsync(request.TournamentId, cancellationToken);
            if (tournament == null)
                throw new InvalidOperationException("Tournament not found.");

            var player = await _playerRepository.GetByIdAsync(request.PlayerId, cancellationToken);
            if (player == null)
                throw new InvalidOperationException("Player not found.");

            var alreadyRegistered = await _registrationRepository.ExistsAsync(
                request.TournamentId, request.PlayerId, cancellationToken);
            if (alreadyRegistered)
                throw new InvalidOperationException("Player already registered to this tournament.");

            var registration = Registration.Create(request.PlayerId, request.TournamentId);
            await _registrationRepository.AddAsync(registration, cancellationToken);

            return registration.Id;
        }
    }


}
