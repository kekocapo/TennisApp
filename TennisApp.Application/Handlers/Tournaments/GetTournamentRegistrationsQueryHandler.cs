using MediatR;
using Microsoft.EntityFrameworkCore;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Queries;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class GetTournamentRegistrationsQueryHandler
    : IRequestHandler<GetTournamentRegistrationsQuery, List<TournamentRegistrationDto>>
    {
        private readonly ITournamentRepository _tournamentRepository;

        public GetTournamentRegistrationsQueryHandler(ITournamentRepository db)
        {
            _tournamentRepository = db;
        }

        public async Task<List<TournamentRegistrationDto>> Handle(GetTournamentRegistrationsQuery request, CancellationToken cancellationToken)
        {
            return await _tournamentRepository.GetRegistrations()
              .Where(r => r.TournamentId == request.TournamentId)
                .Select(r => new TournamentRegistrationDto
                {
                    PlayerId = r.PlayerId.Value,
                    PlayerName = r.Player.FirstName + r.Player.LastName, // assuming nav property
                    SeedPosition = r.Seed,
                    RegisteredAt = r.CreatedAt // assuming column
                })
                .ToListAsync(cancellationToken);
        }
    }

}
