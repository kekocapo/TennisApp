using MediatR;
using TennisApp.Application.Commands.Registrations;
using TennisApp.Application.Contracts.Repositories;

namespace TennisApp.Application.Handlers.Registrations
{
    public class UpdateSeedCommandHandler : IRequestHandler<UpdateSeedCommand>
    {
        private readonly IRegistrationRepository _registrationRepository;

        public UpdateSeedCommandHandler(IRegistrationRepository context)
        {
            _registrationRepository = context;
        }

        public async Task<Unit> Handle(UpdateSeedCommand request, CancellationToken cancellationToken)
        {
            var registration = await _registrationRepository
           .GetByTournamentAndPlayerAsync(request.TournamentId, request.PlayerId, cancellationToken);

            if (registration == null)
                throw new KeyNotFoundException("Player is not registered in this tournament.");

            registration.UpdateSeed(request.Seed);
            await _registrationRepository.UpdateAsync(registration, cancellationToken);

            return Unit.Value;
        }
    }
}
