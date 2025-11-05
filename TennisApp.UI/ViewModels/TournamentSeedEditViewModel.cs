namespace TennisApp.UI.ViewModels
{
    public class TournamentSeedEditViewModel
    {
        public Guid TournamentId { get; set; }
        public string TournamentName { get; set; } = string.Empty;
        public List<PlayerSeedViewModel> Players { get; set; } = new();
    }

}
