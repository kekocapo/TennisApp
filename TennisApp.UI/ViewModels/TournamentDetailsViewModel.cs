namespace TennisApp.UI.ViewModels
{
    public class TournamentDetailsViewModel
    {
        public TournamentViewModel Tournament { get; set; } = default!;
        public List<PlayerViewModel> AvailablePlayers { get; set; } = new();
    }
}
