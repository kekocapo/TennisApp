using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Repositories
{

    public interface IPlayerRepository: IBaseRepository<Player>
    {
        Task<Player?> GetByIdAsync(Guid playerId, CancellationToken cancellationToken);
        Task<Player?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    }

}
