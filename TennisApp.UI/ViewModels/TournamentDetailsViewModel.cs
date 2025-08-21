namespace TennisApp.UI.ViewModels
{
    public class TournamentDetailsViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public int PlayerCount { get; set; }
    }
}
