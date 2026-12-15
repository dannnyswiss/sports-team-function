using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SportsTeamFunction.Interfaces;

namespace SportsTeamFunction;

public class GetTeamsFunction(ISportsTeamsRepository repository, ILogger<GetTeamsFunction> logger)
{
    /// <summary>GET /api/teams, optionally filtered with ?city=</summary>
    [Function("GetTeams")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "teams")] HttpRequest request)
    {
        var city = request.Query["city"].ToString();
        var teams = await repository.GetTeams(city);

        // The count only: request values are not written to the log.
        logger.LogInformation("Returning {Count} teams.", teams.Count);

        return new OkObjectResult(teams);
    }
}
