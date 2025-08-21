using Microsoft.EntityFrameworkCore;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Infrastructure.Persistence;
using TennisApp.Infrastructure.Repositories;

namespace TennisApp.Infrastructure
{

    public class PlayerRepository : BaseRepository<Player>, IPlayerRepository
    {
        public PlayerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Player?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        }

        public async Task<Player?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await _dbSet
                .FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower(), cancellationToken);
        }
    }
}
