using Microsoft.AspNetCore.Mvc;
using TennisApp.UI.Interfaces;
using TennisApp.UI.Models.Auth;

namespace TennisApp.UI.Controllers
{
    public class AuthController : Controller
    {
        private readonly IApiClient _apiClient;

        public AuthController(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var claims = await _apiClient.GetAsync<List<ClaimInfoViewModel>>("user");
            return View(claims);
        }
    }
}
