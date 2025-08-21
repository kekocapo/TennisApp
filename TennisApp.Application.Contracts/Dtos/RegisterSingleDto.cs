namespace TennisApp.Application.Contracts.Dtos
{
    public class RegisterSingleDto
    {
        public Guid TournamentId { get; set; }
        public Guid PlayerId { get; set; }
    }
}
