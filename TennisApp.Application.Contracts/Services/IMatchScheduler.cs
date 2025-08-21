using TennisApp.Domain;

namespace TennisApp.Application.Contracts.Services
{
    public interface IMatchScheduler
    {
        List<Match> ScheduleMatchesForRound(
            Round round,
            List<Registration> registrations);
    }
}
