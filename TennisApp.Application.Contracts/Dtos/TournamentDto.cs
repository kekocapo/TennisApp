using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Dtos
{
    public class TournamentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TournamentType Type { get; set; }
        public IEnumerable<PlayerDto> RegisteredPlayers { get; set; } = new List<PlayerDto>();
    }
}
