namespace TennisApp.Domain
{
    using TennisApp.Domain;

    public enum TournamentType
    {
        Singles,
        Doubles
    }

    public class Tournament : BaseEntity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public TournamentType Type { get; private set; }

        public ICollection<Registration> Registrations { get; private set; } = new List<Registration>();


        public Tournament(string name, string description, DateTime startDate, DateTime endDate, TournamentType type)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            Type = type;
        }

        public void Update(string name, string description, DateTime startDate, DateTime endDate, TournamentType type)
        {
            Name = name;
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            Type = type;
        }
    }
}