namespace TennisApp.UI.ViewModels
{
    public class PlayerSeedViewModel
    {
        public Guid PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int Seed { get; set; }
    }

}
