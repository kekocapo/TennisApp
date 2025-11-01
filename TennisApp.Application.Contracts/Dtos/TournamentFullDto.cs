using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Dtos
{
    public class TournamentFullDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TournamentType Type { get; set; }

        public List<TournamentRegistrationDto> RegisteredPlayers { get; set; } = new();
    }
}
