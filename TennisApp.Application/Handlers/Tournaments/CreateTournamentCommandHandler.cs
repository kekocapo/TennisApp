using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Commands.Tournaments;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class CreateTournamentCommandHandler : IRequestHandler<CreateTournamentCommand, Guid>
    {
        private readonly ITournamentRepository _repository;

        public CreateTournamentCommandHandler(ITournamentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateTournamentCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Tournament;
            var tournament = new Tournament(dto.Name, dto.Description, dto.StartDate, dto.EndDate, dto.Type);
            await _repository.AddAsync(tournament, cancellationToken);
            return tournament.Id;
        }
    }
}
