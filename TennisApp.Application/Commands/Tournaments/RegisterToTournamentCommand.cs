using MediatR;

namespace TennisApp.Application.Commands.Tournaments
{
    public record RegisterToTournamentCommand(Guid TournamentId, Guid PlayerId) : IRequest<Guid>;

}
