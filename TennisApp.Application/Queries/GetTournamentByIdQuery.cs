using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Queries
{
    public record GetTournamentByIdQuery(Guid Id) : IRequest<TournamentDto?>;

}
