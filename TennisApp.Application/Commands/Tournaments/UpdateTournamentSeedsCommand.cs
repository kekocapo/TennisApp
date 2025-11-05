using MediatR;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Commands.Tournaments
{
    public record UpdateTournamentSeedsCommand(Guid TournamentId, List<PlayerSeedDto> Players)
     : IRequest;

}
