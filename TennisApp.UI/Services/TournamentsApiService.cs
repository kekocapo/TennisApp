using TennisApp.Application.Contracts.Dtos;
using TennisApp.Domain;
using TennisApp.UI.Interfaces;
using TennisApp.UI.ViewModels;

namespace TennisApp.UI.Services
{
    public class TournamentsApiService : ITournamentsApiService
    {
        private readonly IApiClient _apiClient;

        public TournamentsApiService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IEnumerable<TournamentViewModel>> GetTournamentsAsync()
        {
            return await _apiClient.GetAsync<IEnumerable<TournamentViewModel>>("tournaments");
        }

        public async Task<TournamentViewModel> GetTournamentAsync(Guid id)
        {
            return await _apiClient.GetAsync<TournamentViewModel>($"tournaments/{id}");
        }

        public async Task<bool> CreateTournamentAsync(TournamentViewModel model)
        {
            // Assuming API returns the created object
            var result = await _apiClient.PostAsync<TournamentViewModel, TournamentViewModel>("tournaments", model);
            return result != null;
        }

        public async Task<bool> UpdateTournamentAsync(TournamentViewModel model)
        {
            var result = await _apiClient.PostAsync<TournamentViewModel, TournamentViewModel>($"tournaments/{model.Id}", model);
            return result != null;
        }

        public async Task<bool> DeleteTournamentAsync(Guid id)
        {
            // For DELETE, we can extend ApiClient later; for now use GET or Post if API supports it
            return await Task.FromResult(true); // Adjust based on API
        }

        public async Task<List<PlayerViewModel>> GetAvailablePlayersAsync(Guid tournamentId)
        {
            return await _apiClient.GetAsync<List<PlayerViewModel>>(
                $"tournaments/{tournamentId}/available-players");
        }

        public async Task<bool> RegisterPlayerAsync(Guid tournamentId, Guid playerId)
        {
            var response = await _apiClient.PostAsync<Guid, object>(
                $"tournaments/{tournamentId}/register", playerId);
            return response != null;
        }

        public async Task<bool> UpdateSeedPositionsAsync(Guid tournamentId, List<PlayerSeedViewModel> model)
        {
            
            var dtoList = model
                .Select(vm => new PlayerSeedDto
                {
                    PlayerId = vm.PlayerId,
                    Seed = vm.Seed
                })
                .ToList();

            var response = await _apiClient.PostAsync<List<PlayerSeedDto>, bool>(
                $"tournaments/{tournamentId}/updateSeeds",
                dtoList
            );

            return response;
        }

       
    }
}
