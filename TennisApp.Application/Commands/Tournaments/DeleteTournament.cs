using MediatR;

namespace TennisApp.Application.Commands.Tournaments
{
    public record DeleteTournamentCommand(Guid TournamentId) : IRequest;

}
