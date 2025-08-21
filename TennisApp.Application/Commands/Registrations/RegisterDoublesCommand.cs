using MediatR;

namespace TennisApp.Application.Commands.Registrations
{
    public record RegisterDoubleCommand(Guid TournamentId, Guid Player1Id, Guid Player2Id) : IRequest;

}
