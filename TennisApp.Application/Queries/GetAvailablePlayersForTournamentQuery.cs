using MediatR;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Queries
{
    public record GetAvailablePlayersForTournamentQuery(Guid TournamentId)
       : IRequest<List<PlayerDto>>;
}
