namespace TennisApp.Domain
{
    using TennisApp.Domain;

    public class Team : BaseEntity
    {
        public ICollection<TeamPlayer> Players { get; private set; } = new List<TeamPlayer>();
        public ICollection<Registration> Registrations { get; private set; } = new List<Registration>();
    }

}