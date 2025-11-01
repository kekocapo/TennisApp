using Microsoft.EntityFrameworkCore;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Infrastructure.Persistence;
using TennisApp.Infrastructure.Repositories;

namespace TennisApp.Infrastructure
{
    public class TournamentRepository : BaseRepository<Tournament>, ITournamentRepository
    {
        private readonly ApplicationDbContext _context;

        public TournamentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }


        public IQueryable<Registration> GetRegistrations()
        {
            // Expose registrations as a queryable so handlers can filter/project as needed
            return _context.Registrations
            .Include(r => r.Player) // Registration has Player nav property
            .AsQueryable();
        }

        public async Task<Tournament?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(t => t.Registrations) // Include registrations
                    .ThenInclude(r => r.Player) // Include players in registrations
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<Tournament?> GetFullByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(t => t.Registrations)
                    .ThenInclude(r => r.Player)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }
    }
}
