namespace TennisApp.Application.Contracts.Dtos
{
    public class PlayerStandingDto
    {
        public Guid PlayerId { get; set; }
        public string PlayerName { get; set; }
        public int CurrentPosition { get; set; }
    }

}
