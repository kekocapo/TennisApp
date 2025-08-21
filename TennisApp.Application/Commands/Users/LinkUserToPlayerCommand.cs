using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TennisApp.Application.Commands.Users
{
    public class LinkUserToPlayerCommand : IRequest<Guid> // Usando MediatR
    {
        public Guid UserId { get; set; }
        public Guid PlayerId { get; set; }
    }
}
