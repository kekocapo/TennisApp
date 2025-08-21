using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Commands.Tournaments
{
    public record UpdateTournamentCommand(UpdateTournamentDto Tournament) : IRequest;

}
