using MediatR;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Queries
{
    public record GetTournamentByIdQuery(Guid Id) : IRequest<TournamentDto?>;

}
