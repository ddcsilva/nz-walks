using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Controllers;

[ApiController]
[Route("api/regioes")]
public class RegioesController(NZWalksDbContext db) : ControllerBase
{
    [HttpGet, EndpointSummary("Listar regiões em ordem alfabética")]
    public Task<List<RegiaoDto>> Listar(CancellationToken ct) =>
        db.Regioes.OrderBy(r => r.Nome).ThenBy(r => r.Sigla)
            .Select(r => new RegiaoDto(r.Id, r.Sigla, r.Nome, r.ImagemUrl)).ToListAsync(ct);

    [HttpGet("{id:guid}"), EndpointSummary("Consultar uma região")]
    [ProducesResponseType<RegiaoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegiaoDto>> Obter(Guid id, CancellationToken ct)
    {
        var regiao = await db.Regioes.FindAsync([id], ct);
        return regiao is null ? NotFound() : RegiaoDto.De(regiao);
    }

    [HttpPost, EndpointSummary("Cadastrar uma região com sigla única de três letras")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RegiaoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegiaoDto>> Criar(DadosRegiao dados, CancellationToken ct)
    {
        var sigla = dados.Sigla.ToUpperInvariant();
        if (await db.Regioes.AnyAsync(r => r.Sigla == sigla, ct)) return SiglaDuplicada();

        var regiao = new Regiao { Nome = dados.Nome.Trim(), Sigla = sigla, ImagemUrl = dados.ImagemUrl };
        db.Regioes.Add(regiao);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obter), new { regiao.Id }, RegiaoDto.De(regiao));
    }

    [HttpPut("{id:guid}"), EndpointSummary("Atualizar uma região")]
    [ProducesResponseType<RegiaoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegiaoDto>> Atualizar(Guid id, DadosRegiao dados, CancellationToken ct)
    {
        var regiao = await db.Regioes.FindAsync([id], ct);
        if (regiao is null) return NotFound();
        var sigla = dados.Sigla.ToUpperInvariant();
        if (await db.Regioes.AnyAsync(r => r.Id != id && r.Sigla == sigla, ct)) return SiglaDuplicada();

        regiao.Nome = dados.Nome.Trim();
        regiao.Sigla = sigla;
        regiao.ImagemUrl = dados.ImagemUrl;
        await db.SaveChangesAsync(ct);
        return RegiaoDto.De(regiao);
    }

    [HttpDelete("{id:guid}"), EndpointSummary("Excluir uma região sem caminhadas vinculadas")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        var regiao = await db.Regioes.FindAsync([id], ct);
        if (regiao is null) return NotFound();
        if (await db.Caminhadas.AnyAsync(c => c.RegiaoId == id, ct))
            return Problem(statusCode: 409, detail: "A região ainda possui caminhadas vinculadas.");

        db.Regioes.Remove(regiao);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private ObjectResult SiglaDuplicada() => Problem(statusCode: 409, detail: "A sigla já está em uso.");
}
