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
    public class UpdateTournamentCommandHandler : IRequestHandler<UpdateTournamentCommand>
    {
        private readonly ITournamentRepository _repository;

        public UpdateTournamentCommandHandler(ITournamentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateTournamentCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Tournament;
            var existing = await _repository.GetByIdAsync(dto.Id, cancellationToken);
            if (existing == null) throw new KeyNotFoundException("Tournament not found");

            existing.Update(dto.Name, dto.Description, dto.StartDate, dto.EndDate, dto.Type);
            await _repository.UpdateAsync(existing, cancellationToken);
            return Unit.Value;
        }
    }
}
