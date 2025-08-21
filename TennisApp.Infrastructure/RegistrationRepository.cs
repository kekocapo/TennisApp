using Microsoft.EntityFrameworkCore;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Infrastructure.Persistence;
using TennisApp.Infrastructure.Repositories;

namespace TennisApp.Infrastructure
{
    public class RegistrationRepository : BaseRepository<Registration>, IRegistrationRepository
    {
        public RegistrationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsAsync(Guid tournamentId, Guid playerId, CancellationToken cancellationToken)
        {
            return await _dbSet
                .AnyAsync(r => r.TournamentId == tournamentId && r.PlayerId == playerId, cancellationToken);
        }

        public async Task<Registration?> GetByTournamentAndPlayerAsync(Guid tournamentId, Guid playerId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(r => r.TournamentId == tournamentId && r.PlayerId == playerId, cancellationToken);
        }

        public async Task UpdateAsync(Registration registration, CancellationToken cancellationToken)
        {
            _dbSet.Update(registration);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Registration>> GetByTournamentIdAsync(Guid tournamentId, CancellationToken cancellationToken)
        {
            return await _dbSet
                .Where(r => r.TournamentId == tournamentId)
                .ToListAsync(cancellationToken);
        }
    }
}
