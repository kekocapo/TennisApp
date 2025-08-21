using MediatR;
using TennisApp.Application.Commands.Registrations;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Registrations
{
    public class RegisterSingleCommandHandler : IRequestHandler<RegisterSingleCommand>
    {
        private readonly IRegistrationRepository _registrationRepository;

        public RegisterSingleCommandHandler(IRegistrationRepository registrationRepository)
        {
            _registrationRepository = registrationRepository;
        }

        public async Task<Unit> Handle(RegisterSingleCommand request, CancellationToken cancellationToken)
        {
            var registration = Registration.RegisterSingle(request.TournamentId, request.PlayerId);
            await _registrationRepository.AddAsync(registration);
            return Unit.Value;
        }
    }
}
