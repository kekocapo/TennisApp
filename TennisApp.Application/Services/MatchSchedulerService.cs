namespace TennisApp.Application.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TennisApp.Application.Contracts.Services;
    using TennisApp.Domain;

    public class MatchScheduler : IMatchScheduler
    {
        public List<Match> ScheduleMatchesForRound(
            Round round,
            List<Registration> registrations)
        {
            // Sort registrations by seed ascending (1 is top seed)
            var orderedRegs = registrations
                .OrderBy(r => r.Seed)
                .ToList();

            var matches = new List<Match>();

            int faceOffset = (int)round.RoundType;

            // Map seed to index for quick access
            var seedIndexMap = orderedRegs.Select((r, i) => new { r.Seed, Index = i })
                                         .ToDictionary(x => x.Seed, x => x.Index);

            int count = orderedRegs.Count;

            // We'll build matches from bottom seed to top seed (high seed number to low)
            for (int i = count - 1; i >= 0; i--)
            {
                var currentReg = orderedRegs[i];

                int opponentSeed = currentReg.Seed - faceOffset;

                if (opponentSeed < 1)
                {
                    // Current player has no opponent above

                    // If this player is #1 and top idle players exist, make them face each other
                    if (currentReg.Seed == 1)
                    {
                        // Check if #2 is idle (no match scheduled)
                        var player2 = orderedRegs.FirstOrDefault(r => r.Seed == 2);
                        if (player2 != null)
                        {
                            // Has match? We'll decide after loop
                            // For now, we add a placeholder, will validate later
                            matches.Add(CreatePlaceholderMatch(round.Id, currentReg, player2));
                        }
                        // Else no opponent at all
                    }
                    else
                    {
                        // Placeholder: Player faces winner of match from player below (seed +1)
                        int belowSeed = currentReg.Seed + 1;
                        var belowPlayer = orderedRegs.FirstOrDefault(r => r.Seed == belowSeed);

                        if (belowPlayer != null)
                        {
                            // Add a placeholder for now, we'll handle winner logic in the domain
                            matches.Add(CreatePlaceholderMatch(round.Id, currentReg, null, belowPlayer));
                        }
                    }
                }
                else
                {
                    // Has a direct opponent

                    var opponentReg = orderedRegs.FirstOrDefault(r => r.Seed == opponentSeed);
                    if (opponentReg != null)
                    {
                        // Avoid duplicate matches: only add match if current seed > opponent seed to keep bottom to top
                        if (currentReg.Seed > opponentReg.Seed)
                        {
                            matches.Add(CreateMatch(round.Id, currentReg, opponentReg));
                        }
                    }
                }
            }

            // Now handle if both #1 and #2 are idle: make them face each other
            var seed1HasMatch = matches.Any(m => m.Player1Id == orderedRegs[0].PlayerId || m.Player2Id == orderedRegs[0].PlayerId);
            var seed2HasMatch = matches.Any(m => m.Player1Id == orderedRegs[1].PlayerId || m.Player2Id == orderedRegs[1].PlayerId);
            if (!seed1HasMatch && !seed2HasMatch)
            {
                // Remove placeholders involving #1 or #2 if any, and add direct match 1v2
                matches.RemoveAll(m => m.Player1Id == orderedRegs[0].PlayerId || m.Player2Id == orderedRegs[0].PlayerId);
                matches.RemoveAll(m => m.Player1Id == orderedRegs[1].PlayerId || m.Player2Id == orderedRegs[1].PlayerId);

                matches.Add(CreateMatch(round.Id, orderedRegs[0], orderedRegs[1]));
            }

            return matches;
        }

        private Match CreateMatch(Guid roundId, Registration playerA, Registration playerB)
        {
            return Match.CreateSingles(roundId, playerA.PlayerId!.Value, playerB.PlayerId!.Value);
        }

        private Match CreatePlaceholderMatch(Guid roundId, Registration player, Registration? directOpponent = null, Registration? winnerOfBelow = null)
        {
            // Create a match where player faces either a directOpponent or a placeholder for winnerOfBelow

            if (directOpponent != null)
            {
                return Match.CreateSingles(roundId, player.PlayerId!.Value, directOpponent.PlayerId!.Value);
            }
            else if (winnerOfBelow != null)
            {
                // Use a special marker or nullable player2Id to indicate placeholder
                // For example, player2Id = null means "winner of below's match"
                return new Match(roundId, player.PlayerId!.Value, null, isPlaceholder: true, placeholderDescription: $"Winner of seed {winnerOfBelow.Seed}");
            }
            else
            {
                throw new InvalidOperationException("Cannot create placeholder match without opponent");
            }
        }
    }

}
