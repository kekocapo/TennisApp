using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TennisApp.Application.Contracts.Dtos
{
    public class MatchDto
    {
        public Guid MatchId { get; set; }
        public Guid? Player1Id { get; set; }
        public Guid? Player2Id { get; set; }
        public bool IsPlaceholder { get; set; }
        public string? PlaceholderDescription { get; set; }
    }

}
