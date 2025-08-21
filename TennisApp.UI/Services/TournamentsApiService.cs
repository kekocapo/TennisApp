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
    }
}
