namespace TennisApp.Domain
{
    using TennisApp.Domain;

    public class TeamPlayer
    {
        public Guid PlayerId { get; set; }
        public Player Player { get; set; }

        public Guid TeamId { get; set; }
        public Team Team { get; set; }
    }
}