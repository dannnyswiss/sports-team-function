using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using SportsTeamFunction;
using SportsTeamFunction.Models;
using SportsTeamFunction.Repositories;

namespace SportsTeamsTests;

public class GetTeamsFunctionTests
{
    [Fact]
    public async Task Returns_the_teams_for_the_requested_city()
    {
        var function = new GetTeamsFunction(new SportsTeamsRepository(), NullLogger<GetTeamsFunction>.Instance);
        var context = new DefaultHttpContext();
        context.Request.QueryString = new QueryString("?city=Seattle");

        var result = await function.Run(context.Request);

        var ok = Assert.IsType<OkObjectResult>(result);
        var teams = Assert.IsAssignableFrom<IEnumerable<SportsTeam>>(ok.Value);
        Assert.Equal("Seattle Mariners", Assert.Single(teams).Name);
    }
}
