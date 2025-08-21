using FluentValidation;
using TennisApp.Application.Commands.Matches;

namespace TennisApp.Application.Validators
{
    public class UpdatePlannedStartDateCommandValidator : AbstractValidator<UpdatePlannedStartDateCommand>
    {
        public UpdatePlannedStartDateCommandValidator()
        {
            RuleFor(x => x.MatchId).NotEmpty();
            // PlannedStartDate can be null, so no rule for that
        }
    }

}
