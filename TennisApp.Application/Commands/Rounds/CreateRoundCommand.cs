using MediatR;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Domain.Enums;

namespace TennisApp.Application.Commands.Rounds
{
    public record CreateRoundCommand(
         Guid TournamentId,
         int RoundNumber,
         RoundType RoundType
     ) : IRequest<CreateRoundResultDto>;
}
