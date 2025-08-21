using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Infrastructure.Persistence;
using TennisApp.Infrastructure.Repositories;

namespace TennisApp.Infrastructure
{
    public class RoundRepository : BaseRepository<Round>, IRoundRepository
    {
        public RoundRepository(ApplicationDbContext context) : base(context)
        {
        }
       
    }
}
