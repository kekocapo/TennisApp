using MediatR;

namespace TennisApp.Application.Commands.Users
{
    public class CreateUserCommand : IRequest<Guid>  
    {
        public string Email { get; set; }
        public string AuthId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
