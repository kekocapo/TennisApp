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
    public class DeleteTournamentCommandHandler : IRequestHandler<DeleteTournamentCommand>
    {
        private readonly ITournamentRepository _repository;

        public DeleteTournamentCommandHandler(ITournamentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DeleteTournamentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.TournamentId, cancellationToken);
            if (entity == null) throw new KeyNotFoundException("Tournament not found");

            //_repository..Remove(entity); // Or add DeleteAsync in BaseRepository
            //await _repository._context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
