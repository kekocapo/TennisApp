namespace TennisApp.UI.ViewModels
{
    public class PlayerViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int Seed { get; set; }
    }
}
