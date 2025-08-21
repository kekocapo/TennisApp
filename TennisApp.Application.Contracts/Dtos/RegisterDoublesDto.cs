namespace TennisApp.Application.Contracts.Dtos
{
    public class RegisterDoubleDto
    {
        public Guid TournamentId { get; set; }
        public Guid Player1Id { get; set; }
        public Guid Player2Id { get; set; }
    }
}
