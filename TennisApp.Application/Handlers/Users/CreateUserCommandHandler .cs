using MediatR;
using TennisApp.Application.Commands.Users;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;

namespace TennisApp.Application.Handlers.Users
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPlayerRepository _playerRepository;

        public CreateUserCommandHandler(IUserRepository userRepository, IPlayerRepository playerRepository)
        {
            _userRepository = userRepository;
            _playerRepository = playerRepository;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = User.Create(request.AuthId, request.Email);
            await _userRepository.AddAsync(user, cancellationToken);

            // Match existing player by email
            var player = await _playerRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (player != null && player.UserId == null)
            {
                player.LinkUser(user);
                await _playerRepository.UpdateAsync(player, cancellationToken);
            }

            return user.Id;
        }
    }
}
