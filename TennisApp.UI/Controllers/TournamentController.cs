using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TennisApp.UI.Services;
using TennisApp.UI.ViewModels;

namespace TennisApp.UI.Controllers
{
    public class TournamentController : Controller
    {
        private readonly ITournamentsApiService _tournamentsApiService;

        public TournamentController(ITournamentsApiService tournamentsApiService)
        {
            _tournamentsApiService = tournamentsApiService;
        }

        public async Task<IActionResult> Index()
        {
            var tournaments = await _tournamentsApiService.GetTournamentsAsync();
            return View(tournaments);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var tournament = await _tournamentsApiService.GetTournamentAsync(id);
            ViewBag.Rounds = new List<RoundViewModel>(); // or call API if available
            return View(tournament);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPlayer(Guid tournamentId, Guid playerId)
        {
            // Call your API via _tournamentsApiService
            // Example: await _tournamentsApiService.RegisterPlayerAsync(tournamentId, playerId);
            return RedirectToAction("Details", new { id = tournamentId });
        }
    }
}
