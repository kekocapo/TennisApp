namespace TennisApp.Application.Contracts.Dtos
{
    public class CreateRoundResultDto
    {
        public Guid TournamentId { get; set; }
        public int RoundNumber { get; set; }
        public List<MatchDto> Matches { get; set; } = new();
    }
}
