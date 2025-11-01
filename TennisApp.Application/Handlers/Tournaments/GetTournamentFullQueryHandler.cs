using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Queries;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class GetTournamentFullByIdQueryHandler
     : IRequestHandler<GetTournamentFullByIdQuery, TournamentFullDto?>
    {
        private readonly ITournamentRepository _tournamentRepository;

        public GetTournamentFullByIdQueryHandler(ITournamentRepository tournamentRepository)
        {
            _tournamentRepository = tournamentRepository;
        }

        public async Task<TournamentFullDto?> Handle(GetTournamentFullByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _tournamentRepository.GetFullByIdAsync(request.Id, cancellationToken);

            if (entity == null)
                return null;

            return new TournamentFullDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Type = entity.Type,
                RegisteredPlayers = entity.Registrations.Select(r => new TournamentRegistrationDto
                {
                    PlayerId = r.PlayerId.Value,
                    PlayerName = r.Player.FirstName + " " + r.Player.LastName,
                    SeedPosition = r.Seed,
                    RegisteredAt = r.CreatedAt
                }).ToList()
            };
        }
    }

}
