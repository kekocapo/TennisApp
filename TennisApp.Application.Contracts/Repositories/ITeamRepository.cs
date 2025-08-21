using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Repositories
{
    public interface ITeamRepository : IBaseRepository<Team>
    {
        Task<Team?> FindByPlayerIdsAsync(Guid player1Id, Guid player2Id);
      
    }
}
