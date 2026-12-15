using SportsTeamFunction.Interfaces;
using SportsTeamFunction.Models;

namespace SportsTeamFunction.Repositories;

/// <summary>A fixed, in-memory list that stands in for a database.</summary>
public class SportsTeamsRepository : ISportsTeamsRepository
{
    private static readonly IReadOnlyList<SportsTeam> Teams =
    [
        new("New York Yankees", "New York"),
        new("Los Angeles Dodgers", "Los Angeles"),
        new("Chicago Cubs", "Chicago"),
        new("New York Mets", "New York"),
        new("Seattle Mariners", "Seattle")
    ];

    public Task<IReadOnlyList<SportsTeam>> GetTeams(string? city = null)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return Task.FromResult(Teams);
        }

        IReadOnlyList<SportsTeam> matches =
            Teams.Where(team => team.City.Equals(city, StringComparison.OrdinalIgnoreCase)).ToList();

        return Task.FromResult(matches);
    }
}
