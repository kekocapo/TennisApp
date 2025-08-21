using MediatR;

namespace TennisApp.Application.Commands.Registrations
{
    public record UpdateSeedCommand(Guid TournamentId, Guid PlayerId, int Seed) : IRequest;
}
