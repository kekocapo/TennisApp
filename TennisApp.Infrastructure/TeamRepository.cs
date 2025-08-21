using Microsoft.EntityFrameworkCore;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Infrastructure.Persistence;
using TennisApp.Infrastructure.Repositories;

namespace TennisApp.Infrastructure
{
    public class TeamRepository : BaseRepository<Team>, ITeamRepository
    {
        public TeamRepository(ApplicationDbContext context) : base(context)
        {

        }

        public async Task<Team?> FindByPlayerIdsAsync(Guid player1Id, Guid player2Id)
        {
            return await _dbSet
                .Include(t => t.Players)
                .FirstOrDefaultAsync(t =>
                    t.Players.Count == 2 && // Exactly two players in the team
                    t.Players.Any(tp => tp.PlayerId == player1Id) &&
                    t.Players.Any(tp => tp.PlayerId == player2Id));
        }
    }

}