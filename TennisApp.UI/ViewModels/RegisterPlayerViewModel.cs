using Microsoft.AspNetCore.Mvc.Rendering;

namespace TennisApp.UI.ViewModels
{
    public class RegisterPlayerViewModel
    {
        public Guid TournamentId { get; set; }
        public Guid SelectedPlayerId { get; set; }
        public IEnumerable<SelectListItem> Players { get; set; }
    }
}
