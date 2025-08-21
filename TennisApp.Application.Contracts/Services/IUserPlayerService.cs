using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Services
{
    public interface IUserPlayerService
    {
        Task<User> CreateOrGetUserAsync(string auth0Id, string email, CancellationToken cancellationToken = default);
        Task<Player> RegisterPlayerAsync(
          User user,
          string auth0UserId,
          string firstName,
          string lastName,
          DateTime birthDate,
          string gender,
          string phoneNumber,
          string email,
          CancellationToken cancellationToken = default);
    }
}
