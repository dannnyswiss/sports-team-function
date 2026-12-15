using SportsTeamFunction.Repositories;

namespace SportsTeamsTests;

public class SportsTeamsRepositoryTests
{
    private readonly SportsTeamsRepository _repository = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Without_a_city_every_team_is_returned(string? city)
    {
        var teams = await _repository.GetTeams(city);

        Assert.Equal(5, teams.Count);
    }

    [Theory]
    [InlineData("New York")]
    [InlineData("new york")]
    public async Task City_filter_ignores_case(string city)
    {
        var teams = await _repository.GetTeams(city);

        Assert.Equal(["New York Yankees", "New York Mets"], teams.Select(t => t.Name));
    }

    [Fact]
    public async Task Team_names_are_spelled_correctly()
    {
        var teams = await _repository.GetTeams("Los Angeles");

        Assert.Equal("Los Angeles Dodgers", Assert.Single(teams).Name);
    }

    [Fact]
    public async Task An_unknown_city_has_no_teams()
    {
        Assert.Empty(await _repository.GetTeams("Atlantis"));
    }
}
