using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Infrastructure.Persistence;
using TennisApp.Infrastructure.Repositories;

namespace TennisApp.Infrastructure
{
    public class MatchRepository : BaseRepository<Match>, IMatchRepository
    {
        public MatchRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
