# Sports Team Function

A small Azure Functions app (.NET 10, isolated worker) that returns a list of sports teams.

## Endpoint

`GET /api/teams` returns every team. `GET /api/teams?city=New%20York` filters by city, ignoring case.

```json
[
  { "name": "New York Yankees", "city": "New York" },
  { "name": "New York Mets", "city": "New York" }
]
```

The data is a fixed list behind `ISportsTeamsRepository`, so a database can replace it without changing the function.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and
[Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local).
Create `SportsTeamFunction/local.settings.json` (it is not committed):

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

Then:

```
cd SportsTeamFunction
dotnet run
```

Then open `http://localhost:7121/api/teams`. No function key is needed when running locally.

## Test it

```
dotnet test
```

## License

View-only: you may read this code, but not use it without permission. See [LICENSE](LICENSE).
