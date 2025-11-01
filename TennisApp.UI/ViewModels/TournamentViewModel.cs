using TennisApp.Domain;

namespace TennisApp.UI.ViewModels
{
    public class TournamentViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TournamentType Type { get; set; } = default!;

        public List<PlayerViewModel> RegisteredPlayers { get; set; } = new();
    }

}
