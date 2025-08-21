namespace TennisApp.Application.Contracts.Repositories
{
    using System.Threading.Tasks;
    using TennisApp.Domain;

    public interface IUserRepository: IBaseRepository<User>
    {
        Task<User?> GetByAuth0IdAsync(string auth0Id, CancellationToken cancellationToken);
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);




    }


}
