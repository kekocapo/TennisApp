using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Dtos
{
        public class PlayerDto: BaseDto
        {
            // Nombre del jugador
            public string FirstName { get; set; }

            // Apellido del jugador
            public string LastName { get; set; }

            // Correo electrónico del jugador
            public string Email { get; set; }

            // Fecha de nacimiento del jugador
            public DateTime DateOfBirth { get; set; }

            // Género del jugador (Masculino/Femenino/Otro)
            public string Gender { get; set; }

            // Dirección (opcional)
            public string Address { get; set; }

            // Número de teléfono del jugador
            public string PhoneNumber { get; set; }

            // Rank del jugador, usado para el torneo
            public int Ranking { get; set; }

            // Lista de torneos en los que el jugador está inscrito
            public List<Guid> TournamentIds { get; set; }

            public Guid UserId { get; set; }

            public User User { get; set; }  // Referencia a la entidad User

            public string Name => $"{FirstName} {LastName}";

            public int Seed { get; set; }
    }

}
