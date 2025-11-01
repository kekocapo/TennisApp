using System.ComponentModel.DataAnnotations.Schema;
using TennisApp.Domain;
namespace TennisApp.Domain
{
    public class Registration : BaseEntity
    {
        public Guid TournamentId { get; private set; }
        public Tournament Tournament { get; private set; }

        public Guid? PlayerId { get; private set; }  // Only for singles
        public Player? Player { get; private set; }

        public Guid? TeamId { get; private set; }    // Only for doubles
        public Team? Team { get; private set; }

        public DateTime RegisteredAt { get; private set; }

        // Tournament-specific properties
        public int Seed { get; private set; }
        public int Points { get; private set; }

        [NotMapped]
        public string Name
        {
            get
            {
                if (Player != null)
                {
                    // Singles
                    return $"{Player.FirstName} {Player.LastName}";
                }
                else if (Team != null && Team.Players != null && Team.Players.Count > 0)
                {
                    // Doubles / Teams: concatenate the last names of the first two players
                    var players = Team.Players
                        .Take(2)
                        .Select(tp => tp.Player.LastName)
                        .ToList();

                    return string.Join(" / ", players);
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        private Registration() { }

        public static Registration RegisterSingle(Guid tournamentId, Guid playerId)
        {
            return new Registration
            {
                Id = Guid.NewGuid(),
                TournamentId = tournamentId,
                PlayerId = playerId,
                RegisteredAt = DateTime.UtcNow
            };
        }

        public static Registration RegisterDouble(Guid tournamentId, Guid teamId)
        {
            return new Registration
            {
                Id = Guid.NewGuid(),
                TournamentId = tournamentId,
                TeamId = teamId,
                RegisteredAt = DateTime.UtcNow
            };
        }

        private Registration(Guid playerId, Guid tournamentId)
        {
            PlayerId = playerId;
            TournamentId = tournamentId;
            RegisteredAt = DateTime.UtcNow;
            Id = Guid.NewGuid();
        }

        public static Registration Create(Guid playerId, Guid tournamentId)
        {
            return new Registration(playerId, tournamentId);
        }

        public Registration(Guid tournamentId, Guid? playerId, Guid? teamId, int seed, int initialPoints)
        {
            TournamentId = tournamentId;
            PlayerId = playerId;
            TeamId = teamId;
            RegisteredAt = DateTime.UtcNow;
            Seed = seed;
            Points = initialPoints;
        }

        public void UpdateSeed(int newSeed)
        {
            Seed = newSeed;
        }

        public void AddPoints(int pointsToAdd)
        {
            Points += pointsToAdd;
        }

        public void DeductPoints(int pointsToDeduct)
        {
            Points = Math.Max(0, Points - pointsToDeduct);
        }


    }
}