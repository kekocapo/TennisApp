using MediatR;

namespace TennisApp.Application.Commands.Registrations
{
    public record RegisterSingleCommand(Guid TournamentId, Guid PlayerId) : IRequest;

}
