using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Commands.Users;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain.Exceptions;

namespace TennisApp.Application.Handlers.Users
{
    public class LinkUserToPlayerCommandHandler : IRequestHandler<LinkUserToPlayerCommand, Guid>
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly IUserRepository _userRepository;

        public LinkUserToPlayerCommandHandler(IPlayerRepository playerRepository, IUserRepository userRepository)
        {
            _playerRepository = playerRepository;
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(LinkUserToPlayerCommand request, CancellationToken cancellationToken)
        {
            var player = await _playerRepository.GetByIdAsync(request.PlayerId);
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (player == null || user == null)
                throw new NotFoundException("Player or User not found");

            // Vincula al jugador con el usuario
    
            player.LinkUser(user);
          
            await _playerRepository.UpdateAsync(player, cancellationToken);

            return player.Id;  // Retorna el ID del jugador actualizado
        }
    }
}
