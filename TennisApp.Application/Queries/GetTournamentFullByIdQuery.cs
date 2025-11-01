using MediatR;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Queries
{
    public record GetTournamentFullByIdQuery(Guid Id) : IRequest<TournamentFullDto>;

}
