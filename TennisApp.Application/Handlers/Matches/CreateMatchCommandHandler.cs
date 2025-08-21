using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Commands.Matches;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Domain;
using MatchType = TennisApp.Domain.Enums.MatchType;

namespace TennisApp.Application.Handlers.Matches
{
    //public class CreateMatchCommandHandler : IRequestHandler<CreateMatchCommand, Guid>
    //{
    //    private readonly IMatchRepository _matchRepository;

    //    public CreateMatchCommandHandler(IMatchRepository matchRepository)
    //    {
    //        _matchRepository = matchRepository;
    //    }

    //    //public async Task<Guid> Handle(CreateMatchCommand request, CancellationToken cancellationToken)
    //    //{
    //    //    //Match match;

    //    //    //if (request.MatchType == MatchType.Singles)
    //    //    //{
    //    //    //    match = Match.CreateSingles(request.RoundId, request.Player1Id!.Value, request.Player2Id!.Value, request.PlannedStartDate);
    //    //    //}
    //    //    //else // Doubles
    //    //    //{
    //    //    //    match = Match.CreateDoubles(request.RoundId, request.Team1Id!.Value, request.Team2Id!.Value, request.PlannedStartDate);
    //    //    //}

    //    //    //await _matchRepository.AddAsync(match, cancellationToken);

    //    //    //return match.Id;
    //    //}
    //}

}
