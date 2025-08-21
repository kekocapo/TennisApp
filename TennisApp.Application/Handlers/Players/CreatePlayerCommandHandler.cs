using MediatR;
using TennisApp.Application.Commands.Players;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using TennisApp.Domain.Exceptions;

namespace TennisApp.Application.Handlers.Players
{
    public class CreatePlayerCommandHandler : IRequestHandler<CreatePlayerCommand, Guid>
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly IUserRepository _userRepository;

        public CreatePlayerCommandHandler(IPlayerRepository playerRepository, IUserRepository userRepository)
        {
            _playerRepository = playerRepository;
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(CreatePlayerCommand request, CancellationToken cancellationToken)
        {
            var player = Player.Create(
              request.FirstName,
              request.LastName,
              request.DateOfBirth,
              request.Gender,
              request.PhoneNumber,
              request.Email ,
              null
             );

            await _playerRepository.AddAsync(player, cancellationToken);

            return player.Id;
        }
    }
}
