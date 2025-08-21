using MediatR;
using TennisApp.Application.Commands.Registrations;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Players
{
    public class RegisterDoublesCommandHandler : IRequestHandler<RegisterDoubleCommand>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IPlayerRepository _playerRepository;
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IRegistrationRepository _registrationRepository;

        public RegisterDoublesCommandHandler(
            ITeamRepository teamRepository,
            IPlayerRepository playerRepository,
            ITournamentRepository tournamentRepository,
            IRegistrationRepository registrationRepository)
        {
            _teamRepository = teamRepository;
            _playerRepository = playerRepository;
            _tournamentRepository = tournamentRepository;
            _registrationRepository = registrationRepository;
        }

        public async Task<Unit> Handle(RegisterDoubleCommand request, CancellationToken cancellationToken)
        {
            var player1 = await _playerRepository.GetByIdAsync(request.Player1Id);
            var player2 = await _playerRepository.GetByIdAsync(request.Player2Id);
            if (player1 == null || player2 == null)
                throw new InvalidOperationException("One or both players not found.");

            var tournament = await _tournamentRepository.GetByIdAsync(request.TournamentId);
            if (tournament == null)
                throw new InvalidOperationException("Tournament not found.");

            if (tournament.Type != TournamentType.Doubles)
                throw new InvalidOperationException("Tournament is not of type Doubles.");

            // Check for existing team
            var existingTeam = await _teamRepository.FindByPlayerIdsAsync(request.Player1Id, request.Player2Id);
            Team team;

            if (existingTeam != null)
            {
                team = existingTeam;
            }
            else
            {
                team = new Team();
                team.Players.Add(new TeamPlayer { PlayerId = player1.Id });
                team.Players.Add(new TeamPlayer { PlayerId = player2.Id });
                await _teamRepository.AddAsync(team);
            }

            // Register the team in the tournament
            var registration = Registration.RegisterDouble(tournament.Id, team.Id);
            await _registrationRepository.AddAsync(registration);

            return Unit.Value;
        }
    }

}
