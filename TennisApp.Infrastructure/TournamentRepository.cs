using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Infrastructure.Persistence;
using TennisApp.Infrastructure.Repositories;

namespace TennisApp.Infrastructure
{
    public class TournamentRepository : BaseRepository<Tournament>, ITournamentRepository
    {
        public TournamentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
