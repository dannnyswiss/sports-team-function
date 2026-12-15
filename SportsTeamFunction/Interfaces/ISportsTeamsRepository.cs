using SportsTeamFunction.Models;

namespace SportsTeamFunction.Interfaces;

public interface ISportsTeamsRepository
{
    /// <summary>All teams, or only those in <paramref name="city"/> when one is given.</summary>
    Task<IReadOnlyList<SportsTeam>> GetTeams(string? city = null);
}
