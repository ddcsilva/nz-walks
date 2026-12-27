# NZWalks

[![Build and tests](https://github.com/ddcsilva/NZWalks/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/NZWalks/actions/workflows/ci.yml)
![ASP.NET Core 10](https://img.shields.io/badge/ASP.NET%20Core%2010-57606A?style=flat)
![SQLite](https://img.shields.io/badge/SQLite-57606A?style=flat)

NZWalks is a REST API for managing New Zealand hiking trails and finding walks by region, difficulty and distance. Results run from shortest to longest and include the region and difficulty of each walk.

[Getting started](#getting-started) · [Add a walk](#add-a-walk) · [Endpoints](#endpoints) · [Tests](#tests)

## Which walks are 10 km or shorter?

With the API running locally, try this request in a second terminal.

```sh
curl 'http://localhost:5164/api/caminhadas?ateKm=10&tamanho=2'
```

The sample database returns `200 OK` with `total` set to `2`. These are the two entries in `itens`.

| Walk | Region | Difficulty | Distance |
| --- | --- | --- | ---: |
| Lake Hayes Walkway | Otago | Fácil | 3.2 km |
| Hooker Valley Track | Canterbury | Moderada | 10 km |

The limit includes Hooker Valley Track at exactly 10 km and excludes Roys Peak Track at 16 km. The sample distances are illustrative.

## Getting started

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and use Git to clone the repository.

```sh
git clone https://github.com/ddcsilva/NZWalks.git
cd NZWalks
dotnet run --project NZWalks/NZWalks.API --launch-profile http
```

Open [Swagger UI](http://localhost:5164/swagger) to try the endpoints, or inspect the [OpenAPI document](http://localhost:5164/swagger/v1/swagger.json). The API uses Portuguese route names, query parameters and JSON keys.

The `http` profile starts the API in development mode. On the first run, EF Core applies migrations and creates `NZWalks/NZWalks.API/nzwalks.db` with three walks, two regions and three difficulty levels. SQLite keeps changes between runs without a separate database server.

> **Local use only.** The API accepts writes without authentication. Keep it on localhost.

## Usage

### Filter and page through walks

Combine any of these parameters on `GET /api/caminhadas`. The response includes the number of matches in `total` before pagination.

| Parameter | Meaning | Default or range |
| --- | --- | --- |
| `ateKm` | Maximum distance in kilometres, inclusive | 0.01–10,000 when supplied |
| `regiaoId` | Region ID from `GET /api/regioes` | All regions |
| `dificuldadeId` | Difficulty ID from `GET /api/dificuldades` | All levels |
| `pagina` | Page number | Starts at 1 |
| `tamanho` | Walks per page | 1–100, defaults to 10 |

### Add a walk

Use the region and difficulty IDs from the lookup endpoints above. This example uses Otago and `Fácil` (easy) from the sample database.

```sh
curl -i http://localhost:5164/api/caminhadas \
  -H 'Content-Type: application/json' \
  -d '{
    "nome": "Trilha do mirante",
    "descricao": "Percurso de demonstração com vista para o lago.",
    "distanciaEmKm": 4.5,
    "regiaoId": "20000000-0000-0000-0000-000000000001",
    "dificuldadeId": "10000000-0000-0000-0000-000000000001"
  }'
```

The API returns `201 Created`. Use the URL in the `Location` header to retrieve, update or delete the walk.

### Endpoints

| Resource | Collection | Individual item at `/{id}` |
| --- | --- | --- |
| `/api/caminhadas` | GET, POST | GET, PUT, DELETE |
| `/api/regioes` | GET, POST | GET, PUT, DELETE |
| `/api/dificuldades` | GET | — |

Each region has a unique three-letter code. Reusing a code or deleting a region that still has walks returns `409 Conflict`. Invalid input, including an unknown region or difficulty ID when saving a walk, returns `400 Bad Request` with field-level errors.

## Technical decisions

- **Predictable pagination.** The [walks controller](NZWalks/NZWalks.API/Controllers/CaminhadasController.cs) sorts by distance and then by ID. Walks of equal length keep a consistent order across pages.
- **Region integrity.** The [EF Core model](NZWalks/NZWalks.API/Data/NZWalksDbContext.cs) enforces unique region codes and restricts deletion of regions with linked walks. Move or delete those walks first.

## Tests

Run the integration suite from the repository root.

```sh
dotnet test NZWalks/NZWalks.sln
```

The [xUnit tests](NZWalks/NZWalks.Tests/ApiTests.cs) start the ASP.NET Core API with a temporary SQLite file for each test. They cover creating, reading, updating and deleting walks and regions, validating relationships, filtering, pagination and success responses in the OpenAPI document.

## Origin and credits

NZWalks began in October 2023 as a C# study project using ASP.NET Core 7. The original code defined the domain models in Portuguese and an Entity Framework Core `DbContext`. The .NET 10 update kept those models and added the trail and region endpoints, SQLite migrations, sample data and integration tests.

Sameer Saini’s course [Build ASP.NET Core Web API – Scratch To Finish](https://www.udemy.com/course/build-rest-apis-with-aspnet-core-web-api-entity-framework/) includes a related [NZWalks project](https://github.com/sameer8saini/NZWalks-Solution). The original commits do not identify a specific course or article as the source.

[Danilo Silva](https://github.com/ddcsilva) · [MIT license](LICENSE)
