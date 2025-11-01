using MediatR;
using Microsoft.EntityFrameworkCore;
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
    public class GetAvailablePlayersForTournamentQueryHandler
       : IRequestHandler<GetAvailablePlayersForTournamentQuery, List<PlayerDto>>
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly ITournamentRepository _tournamentRepository;

        public GetAvailablePlayersForTournamentQueryHandler(
            IPlayerRepository playerRepository,
            ITournamentRepository tournamentRepository)
        {
            _playerRepository = playerRepository;
            _tournamentRepository = tournamentRepository;
        }

        public async Task<List<PlayerDto>> Handle(GetAvailablePlayersForTournamentQuery request, CancellationToken cancellationToken)
        {
            // Get registered player IDs
            var registeredIds = await _tournamentRepository
                .GetRegistrations()
                .Where(r => r.TournamentId == request.TournamentId)
                .Select(r => r.PlayerId)
                .ToListAsync(cancellationToken);

            // Get all players that are NOT in the registered list
            return await _playerRepository
                .GetAll()
                .Where(p => !registeredIds.Contains(p.Id))
                .Select(p => new PlayerDto
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                })
                .ToListAsync(cancellationToken);
        }
    }

}
