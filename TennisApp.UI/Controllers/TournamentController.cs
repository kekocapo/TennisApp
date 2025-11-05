using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using TennisApp.Domain;
using TennisApp.UI.Resources.TennisApp.UI.Resources;
using TennisApp.UI.Services;
using TennisApp.UI.ViewModels;

namespace TennisApp.UI.Controllers
{
    public class TournamentController : Controller
    {
        private readonly ITournamentsApiService _tournamentsApiService;
        private readonly IStringLocalizer<Messages> _localizer;

        public TournamentController(
        ITournamentsApiService tournamentsApiService,
        IStringLocalizer<Messages> localizer)
        {
            _tournamentsApiService = tournamentsApiService;
            _localizer = localizer;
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

        [HttpGet]
        public async Task<IActionResult> RegisteredPlayers(Guid id)
        {
            var tournament = await _tournamentsApiService.GetTournamentAsync(id);
            var model = new TournamentSeedEditViewModel
            {
                TournamentId = tournament.Id,
                TournamentName = tournament.Name,
                Players = tournament.RegisteredPlayers.Select(p => new PlayerSeedViewModel
                {
                    PlayerId = p.Id,
                    PlayerName = p.Name,
                    Seed = p.Seed
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSeedPositions(TournamentSeedEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View("RegisteredPlayers", model);

            // Validation: seed > 0
            if (model.Players.Any(p => p.Seed <= 0))
            {
                ModelState.AddModelError("", _localizer["Seed positions must be greater than zero."]);
                return View("RegisteredPlayers", model);
            }

            // Validation: no duplicates
            var duplicates = model.Players
                .GroupBy(p => p.Seed)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicates.Any())
            {
                ModelState.AddModelError("", _localizer["Duplicate seed numbers found: {0}", string.Join(", ", duplicates)]);
                return View("RegisteredPlayers", model);
            }

            await _tournamentsApiService.UpdateSeedPositionsAsync(model.TournamentId, model.Players);

            TempData["SuccessMessage"] = _localizer["Seed positions updated successfully!"].Value;
            return RedirectToAction("Details", new { id = model.TournamentId });
        }
    }
}
