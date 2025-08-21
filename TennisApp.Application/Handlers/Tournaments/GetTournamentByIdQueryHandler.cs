using MediatR;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Queries;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class GetTournamentByIdQueryHandler : IRequestHandler<GetTournamentByIdQuery, TournamentDto?>
    {
        private readonly ITournamentRepository _repository;

        public GetTournamentByIdQueryHandler(ITournamentRepository repository)
        {
            _repository = repository;
        }

        public async Task<TournamentDto?> Handle(GetTournamentByIdQuery request, CancellationToken cancellationToken)
        {
            var tournament = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return tournament == null
                ? null
                : new TournamentDto
                {
                    Id = tournament.Id,
                    Name = tournament.Name,
                    Description = tournament.Description,
                    StartDate = tournament.StartDate,
                    EndDate = tournament.EndDate,
                    Type = tournament.Type
                };
        }
    }
}
