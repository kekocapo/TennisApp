using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Commands.Tournaments;
using TennisApp.Application.Contracts.Repositories;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class UpdateTournamentSeedsCommandHandler
     : IRequestHandler<UpdateTournamentSeedsCommand>
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IRegistrationRepository _registrationRepository;

        public UpdateTournamentSeedsCommandHandler(
            ITournamentRepository tournamentRepository,
            IRegistrationRepository registrationRepository)
        {
            _tournamentRepository = tournamentRepository;
            _registrationRepository = registrationRepository;
        }

        public async Task<Unit> Handle(UpdateTournamentSeedsCommand request, CancellationToken cancellationToken)
        {
            var tournament = await _tournamentRepository.GetByIdAsync(request.TournamentId, cancellationToken);
            if (tournament == null)
                throw new InvalidOperationException("Tournament not found.");

            // Ensure the tournament has registrations loaded
            if (tournament.Registrations == null || !tournament.Registrations.Any())
                throw new InvalidOperationException("No registrations found for this tournament.");

            foreach (var playerSeed in request.Players)
            {
                var registration = tournament.Registrations
                    .FirstOrDefault(r => r.PlayerId == playerSeed.PlayerId);

                if (registration == null)
                    throw new InvalidOperationException($"Player {playerSeed.PlayerId} is not registered in this tournament.");

                // Update the seed (position)
                registration.UpdateSeed(playerSeed.Seed);

                // Optionally, persist individually if your repository expects it
                await _registrationRepository.UpdateAsync(registration, cancellationToken);
            }

            // If your repository updates the aggregate root, call this instead:
            // await _tournamentRepository.UpdateAsync(tournament, cancellationToken);

            return Unit.Value;
        }
    }

}
