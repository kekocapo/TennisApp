namespace TennisApp.UI.ViewModels
{
    public class MatchViewModel
    {
        public string Player1 { get; set; }
        public string Player2 { get; set; }
        public string Winner { get; set; } // null if not yet played
    }
}
