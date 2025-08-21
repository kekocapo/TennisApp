using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Contracts.Services;
using TennisApp.Domain;

namespace TennisApp.Application.Services
{
    public class UserPlayerService : IUserPlayerService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPlayerRepository _playerRepository;

        public UserPlayerService(IUserRepository userRepository, IPlayerRepository playerRepository)
        {
            _userRepository = userRepository;
            _playerRepository = playerRepository;
        }

        public async Task<User> CreateOrGetUserAsync(string auth0Id, string email, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByAuth0IdAsync(auth0Id, cancellationToken);
            if (user != null)
                return user;

            user = User.Create(auth0Id, email);
            await _userRepository.AddAsync(user, cancellationToken);
            return user;
        }

        public async Task<Player> RegisterPlayerAsync(
          User user,
          string auth0UserId,
          string firstName,
          string lastName,
          DateTime birthDate,
          string gender,
          string phoneNumber,
          string email,
          CancellationToken cancellationToken = default)
        {
            if (user == null)
                throw new InvalidOperationException("User must exist to register as player.");

            if (user.PlayerId != null)
                throw new InvalidOperationException("User already linked to a Player.");

            //  Check if a player with this email already exists
            var existingPlayer = await _playerRepository.GetByEmailAsync(email, cancellationToken);
            if (existingPlayer != null)
            {
                // Link the existing player to this user
                existingPlayer.LinkUser(user);
                await _playerRepository.UpdateAsync(existingPlayer, cancellationToken);

                return existingPlayer;
            }

            //  Otherwise create a new player
            var player = Player.Create(firstName, lastName, birthDate, gender, phoneNumber, email, user.Id);

            user.LinkToPlayer(player);

            await _playerRepository.AddAsync(player, cancellationToken);

            return player;
        }

    }

}
