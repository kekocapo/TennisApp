using MediatR;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Commands.Tournaments
{
    public record CreateTournamentCommand(CreateTournamentDto Tournament) : IRequest<Guid>;

}
