using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Controllers;

[ApiController]
[Route("api/dificuldades")]
public class DificuldadesController(NZWalksDbContext db) : ControllerBase
{
    [HttpGet, EndpointSummary("Consultar os níveis de dificuldade disponíveis")]
    public Task<List<DificuldadeDto>> Listar(CancellationToken ct) =>
        db.Dificuldades.OrderBy(d => d.Id)
            .Select(d => new DificuldadeDto(d.Id, d.Nome)).ToListAsync(ct);
}
