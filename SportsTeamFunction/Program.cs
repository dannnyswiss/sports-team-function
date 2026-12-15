using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SportsTeamFunction.Interfaces;
using SportsTeamFunction.Repositories;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();
builder.Services.AddSingleton<ISportsTeamsRepository, SportsTeamsRepository>();

builder.Build().Run();
