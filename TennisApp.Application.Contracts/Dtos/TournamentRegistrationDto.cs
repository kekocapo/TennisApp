namespace TennisApp.Application.Contracts.Dtos
{
    public class TournamentRegistrationDto
    {
        public Guid PlayerId { get; set; }
        public string PlayerName { get; set; } = default!;
        public int? SeedPosition { get; set; }  // optional
        public DateTime RegisteredAt { get; set; }
    }
}
