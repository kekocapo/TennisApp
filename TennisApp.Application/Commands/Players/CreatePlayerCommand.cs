using MediatR;

namespace TennisApp.Application.Commands.Players
{
    public class CreatePlayerCommand : IRequest<Guid> // Usando MediatR
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int Ranking { get; set; }
        public Guid? UserId { get; set; }  // Se asocia con el UserId al crear un jugador

        public List<Guid> TournamentIds { get; set; }

        
    }
}
