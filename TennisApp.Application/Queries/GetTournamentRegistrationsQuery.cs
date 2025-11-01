using MediatR;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Queries
{
    public record GetTournamentRegistrationsQuery(Guid TournamentId) : IRequest<List<TournamentRegistrationDto>>;

}
