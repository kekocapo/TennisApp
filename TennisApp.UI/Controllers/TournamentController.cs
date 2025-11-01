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

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var tournament = await _tournamentsApiService.GetTournamentAsync(id);
            var availablePlayers = await _tournamentsApiService.GetAvailablePlayersAsync(id);

            var vm = new TournamentDetailsViewModel
            {
                Tournament = tournament,
                AvailablePlayers = availablePlayers
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPlayer(Guid tournamentId, Guid playerId)
        {
            await _tournamentsApiService.RegisterPlayerAsync(tournamentId, playerId);
            return RedirectToAction("Details", new { id = tournamentId });
        }
    }
}
