using MediatR;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Queries;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Tournaments
{
    public class GetTournamentByIdQueryHandler : IRequestHandler<GetTournamentByIdQuery, TournamentDto?>
    {
        private readonly ITournamentRepository _repository;

        public GetTournamentByIdQueryHandler(ITournamentRepository repository)
        {
            _repository = repository;
        }

        public async Task<TournamentDto?> Handle(GetTournamentByIdQuery request, CancellationToken cancellationToken)
        {
            var tournament = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return tournament == null
                ? null
                : new TournamentDto
                {
                    Id = tournament.Id,
                    Name = tournament.Name,
                    Description = tournament.Description,
                    StartDate = tournament.StartDate,
                    EndDate = tournament.EndDate,
                    Type = tournament.Type,
                    RegisteredPlayers = tournament.Registrations
                        .Where(r => r.Player != null && r.TournamentId == tournament.Id) // only singles
                        .Select(r => new PlayerDto
                        {
                            Id = r.Player!.Id,
                            FirstName = r.Player.FirstName,
                            LastName = r.Player.LastName,
                            Email = r.Player.Email,                          
                            Gender = r.Player.Gender,                       
                            PhoneNumber = r.Player.PhoneNumber,
                            TournamentIds = r.Player.Registrations
                                .Select(reg => reg.TournamentId)
                                .ToList(),
                            User = r.Player.User,
                            Seed = r.Seed
                })
                .ToList()
                };
        }
    }
}
