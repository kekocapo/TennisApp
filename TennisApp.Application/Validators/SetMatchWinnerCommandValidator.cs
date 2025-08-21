using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Validators
{
    public class SetMatchWinnerCommandValidator : AbstractValidator<SetMatchWinnerCommand>
    {
        public SetMatchWinnerCommandValidator()
        {
            RuleFor(x => x.MatchId).NotEmpty();
            RuleFor(x => x.WinnerId).NotEmpty();
        }
    }
}
