using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Domain.Enums;

namespace TennisApp.Domain
{
    public class Round : BaseEntity
    {
        public Guid TournamentId { get; private set; }
        public Tournament Tournament { get; private set; }

        public string Name { get; private set; }  // e.g., "Quarterfinals", "Semi-finals", "Final"

        public RoundType RoundType { get; private set; }

        public int Number { get; private set; }  // e.g., 1 for first round, 2 for second round, etc.

        public DateTime? StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }

        // Navigation property: Matches in this round
        public ICollection<Match> Matches { get; private set; } = new List<Match>();

        private Round() { } // For EF Core

        public Round(Guid tournamentId, string name, int number, RoundType roundType, DateTime? startDate = null, DateTime? endDate = null)
        {
            TournamentId = tournamentId;
            Name = name;
            Number = number;
            StartDate = startDate;
            EndDate = endDate;
            RoundType = roundType;
        }

        // Example method to update dates
        public void UpdateDates(DateTime? startDate, DateTime? endDate)
        {
            StartDate = startDate;
            EndDate = endDate;
        }
    }

}
