namespace TennisApp.UI.Interfaces
{
    public interface IApiClient
    {
        Task<T> GetAsync<T>(string endpoint, string token = null);
        Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data, string token = null);
    }
}
