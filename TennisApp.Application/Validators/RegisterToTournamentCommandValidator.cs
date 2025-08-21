
namespace TennisApp.Application.Validators
{
    using FluentValidation;
    using TennisApp.Application.Commands.Tournaments;

    public class RegisterToTournamentCommandValidator : AbstractValidator<RegisterToTournamentCommand>
    {
        public RegisterToTournamentCommandValidator()
        {
            RuleFor(x => x.TournamentId).NotEmpty().WithMessage("TournamentId is required.");
            RuleFor(x => x.PlayerId).NotEmpty().WithMessage("PlayerId is required.");
        }
    }

}
