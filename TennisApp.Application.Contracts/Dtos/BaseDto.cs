using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TennisApp.Application.Contracts.Dtos
{
    public class BaseDto
    {
        // ID único para la entidad
        public Guid Id { get; set; }

        // Fecha de creación de la entidad
        public DateTime CreatedAt { get; set; }

        // Fecha de la última actualización de la entidad
        public DateTime UpdatedAt { get; set; }
    }
}
