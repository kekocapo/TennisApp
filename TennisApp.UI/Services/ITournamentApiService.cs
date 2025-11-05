using TennisApp.UI.ViewModels;

namespace TennisApp.UI.Services
{
    public interface ITournamentsApiService
    {
        Task<IEnumerable<TournamentViewModel>> GetTournamentsAsync();
        Task<TournamentViewModel> GetTournamentAsync(Guid id);
        Task<bool> CreateTournamentAsync(TournamentViewModel model);
        Task<bool> UpdateTournamentAsync(TournamentViewModel model);
        Task<bool> DeleteTournamentAsync(Guid id);
        Task<List<PlayerViewModel>> GetAvailablePlayersAsync(Guid tournamentId);
        Task<bool> RegisterPlayerAsync(Guid tournamentId, Guid playerId);
        Task<bool> UpdateSeedPositionsAsync(Guid tournamentId, List<PlayerSeedViewModel> model);
    }
}
