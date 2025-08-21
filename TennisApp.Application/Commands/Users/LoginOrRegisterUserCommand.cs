using MediatR;

namespace TennisApp.Application.Commands.Users
{
    public class LoginOrRegisterUserCommand : IRequest<UserDto>
    {
        public string Auth0Id { get; init; }
        public string Email { get; init; }

        public LoginOrRegisterUserCommand(string auth0Id, string email)
        {
            Auth0Id = auth0Id;
            Email = email;
        }
    }

}
