using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Repositories
{
    public interface IRegistrationRepository : IBaseRepository<Registration>
    {
        Task<bool> ExistsAsync(Guid tournamentId, Guid playerId, CancellationToken cancellationToken);
        Task<Registration?> GetByTournamentAndPlayerAsync(Guid tournamentId, Guid playerId, CancellationToken cancellationToken = default);
        Task UpdateAsync(Registration registration, CancellationToken cancellationToken = default);
        Task<List<Registration>> GetByTournamentIdAsync(Guid tournamentId, CancellationToken cancellationToken);
    }
}
