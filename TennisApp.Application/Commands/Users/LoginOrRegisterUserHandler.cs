using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;

namespace TennisApp.Application.Commands.Users
{
    public class LoginOrRegisterUserHandler : IRequestHandler<LoginOrRegisterUserCommand, UserDto>
    {
        private readonly IUserRepository _userRepository;

        public LoginOrRegisterUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto> Handle(LoginOrRegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByAuth0IdAsync(request.Auth0Id, cancellationToken);

            if (user == null)
            {
                user = User.Create(request.Auth0Id, request.Email);
                await _userRepository.AddAsync(user, cancellationToken);
            }

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                IsLinkedToPlayer = user.PlayerId.HasValue
            };
        }
    }

}
