using FluentValidation;
using TennisApp.Application.Commands.Matches;
using MatchType = TennisApp.Domain.Enums.MatchType;

namespace TennisApp.Application.Validators
{
    public class CreateMatchCommandValidator : AbstractValidator<CreateMatchCommand>
    {
        public CreateMatchCommandValidator()
        {
            RuleFor(x => x.RoundId).NotEmpty();

            When(x => x.MatchType == MatchType.Singles, () =>
            {
                RuleFor(x => x.Player1Id).NotNull();
                RuleFor(x => x.Player2Id).NotNull();
                RuleFor(x => x.Team1Id).Null();
                RuleFor(x => x.Team2Id).Null();
            });

            When(x => x.MatchType == MatchType.Doubles, () =>
            {
                RuleFor(x => x.Team1Id).NotNull();
                RuleFor(x => x.Team2Id).NotNull();
                RuleFor(x => x.Player1Id).Null();
                RuleFor(x => x.Player2Id).Null();
            });
        }
    }

}
