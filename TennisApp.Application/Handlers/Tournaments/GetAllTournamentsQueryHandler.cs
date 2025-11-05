using MediatR;
using Microsoft.EntityFrameworkCore;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Queries;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class GetAllTournamentsQueryHandler : IRequestHandler<GetAllTournamentsQuery, List<TournamentDto>>
    {
        private readonly ITournamentRepository _repository;

        public GetAllTournamentsQueryHandler(ITournamentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TournamentDto>> Handle(GetAllTournamentsQuery request, CancellationToken cancellationToken)
        {
            return await _repository
                .GetAll()
                .Select(t => new TournamentDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    Type = t.Type,
                    RegisteredPlayers = t.Registrations.Select(x => new PlayerDto { FirstName = x.Name })
                })
                .ToListAsync(cancellationToken);
        }
    }
}
