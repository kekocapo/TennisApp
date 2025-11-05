using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TennisApp.UI.Interfaces;

namespace TennisApp.UI.Services
{
    public class ApiClient: IApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IAccessTokenProvider _tokenProvider;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };

        public ApiClient(HttpClient httpClient, IAccessTokenProvider tokenProvider)
        {
            _httpClient = httpClient;
            _tokenProvider = tokenProvider;
        }

        // -------------------------------
        // Public Methods
        // -------------------------------

        public async Task<T> GetAsync<T>(string endpoint, string? token = null)
            => await SendAsync<T>(HttpMethod.Get, endpoint, null, token);

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data, string? token = null)
            => await SendAsync<TResponse>(HttpMethod.Post, endpoint, data, token);

        // Optional future helpers:
        // public async Task<TResponse> PutAsync<TRequest, TResponse>(string endpoint, TRequest data, string? token = null)
        //     => await SendAsync<TResponse>(HttpMethod.Put, endpoint, data, token);

        // public async Task DeleteAsync(string endpoint, string? token = null)
        //     => await SendAsync<object>(HttpMethod.Delete, endpoint, null, token);

        // -------------------------------
        // Core Request Logic (Centralized)
        // -------------------------------

        private async Task<T> SendAsync<T>(HttpMethod method, string endpoint, object? data = null, string? token = null)
        {
            token ??= await _tokenProvider.GetAccessToken();

            using var request = new HttpRequestMessage(method, endpoint);

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            if (data is not null)
            {
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            var response = await _httpClient.SendAsync(request);

            // 🔒 Handle Unauthorized globally
            if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException("Unauthorized. Redirect to login.");

            // Throw for other non-success statuses
            response.EnsureSuccessStatusCode();

            // Return default for NoContent
            if (response.StatusCode == HttpStatusCode.NoContent)
                return default!;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(content, _jsonOptions)!;
        }
    }
}
