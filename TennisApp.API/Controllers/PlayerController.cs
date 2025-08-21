using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TennisApp.Application.Commands.Players;
using TennisApp.Application.Contracts.Dtos;
using TennisApp.Application.Contracts.Services;

namespace TennisApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PlayerController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUserPlayerService _userPlayerService;
        private readonly IHttpContextAccessor _httpContextAccessor;

  
        public PlayerController(IMediator mediator, IUserPlayerService userPlayerService, IHttpContextAccessor httpContextAccessor)
        {
            _userPlayerService = userPlayerService;
            _httpContextAccessor = httpContextAccessor;
            _mediator = mediator;
        }


        /// <summary>
        /// Creates a new player in the system.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreatePlayer([FromBody] CreatePlayerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required.");

            var command = new CreatePlayerCommand
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Email = dto.Email,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber
            };

            var playerId = await _mediator.Send(command);

            return Ok(playerId);
        }

        // Helper to get Auth0 user ID from JWT claims
        private string GetAuth0UserId()
        {
            var userId = _httpContextAccessor.HttpContext?
                        .User?
                        .FindFirst(ClaimTypes.NameIdentifier)?.Value // This maps to "sub" in JWT
                        ?? _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("User ID not found in token.");

            return userId;
        }

        private string GetEmailFromClaims()
        {
            var email = User.Claims.FirstOrDefault(c => c.Type == "https://myapp.example.com/email")?.Value;
            if (string.IsNullOrEmpty(email))
            {
                throw new Exception("Email claim not found");
            }
            return email;
        }

        /// <summary>
        /// Registers a new player in the system.
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterPlayer([FromBody] RegisterPlayerDto dto)
        {
            try
            {
                var auth0UserId = GetAuth0UserId();
                var email = dto.Email;

                var user = await _userPlayerService.CreateOrGetUserAsync(auth0UserId, email);

                var player = await _userPlayerService.RegisterPlayerAsync(
                    user,
                    auth0UserId,
                    dto.FirstName,
                    dto.LastName,
                    dto.BirthDate,
                    dto.Gender,
                    dto.PhoneNumber,
                    email 
                );

                return Ok(player.Id);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

}
