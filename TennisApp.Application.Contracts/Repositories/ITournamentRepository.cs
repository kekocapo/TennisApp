using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Repositories
{
    public interface ITournamentRepository : IBaseRepository<Tournament>
    {
        IQueryable<Registration> GetRegistrations();

        Task<Tournament?> GetFullByIdAsync(Guid id, CancellationToken cancellationToken = default);

    }
}
