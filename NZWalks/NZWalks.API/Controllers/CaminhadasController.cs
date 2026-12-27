using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Controllers;

[ApiController]
[Route("api/caminhadas")]
public class CaminhadasController(NZWalksDbContext db) : ControllerBase
{
    [HttpGet, EndpointSummary("Filtrar trilhas por região, dificuldade e distância máxima")]
    [ProducesResponseType<Pagina<CaminhadaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<Pagina<CaminhadaDto>> Listar(
        [FromQuery] Guid? regiaoId, [FromQuery] Guid? dificuldadeId,
        [FromQuery, Range(0.01, 10000)] double? ateKm,
        [FromQuery, Range(1, 1000000)] int pagina = 1,
        [FromQuery, Range(1, 100)] int tamanho = 10,
        CancellationToken ct = default)
    {
        var consulta = db.Caminhadas.AsQueryable();
        if (regiaoId.HasValue) consulta = consulta.Where(c => c.RegiaoId == regiaoId);
        if (dificuldadeId.HasValue) consulta = consulta.Where(c => c.DificuldadeId == dificuldadeId);
        if (ateKm.HasValue) consulta = consulta.Where(c => c.DistanciaEmKm <= ateKm);

        var total = await consulta.CountAsync(ct);
        var itens = await Projetar(consulta.OrderBy(c => c.DistanciaEmKm).ThenBy(c => c.Id)
            .Skip((pagina - 1) * tamanho).Take(tamanho)).ToListAsync(ct);
        return new(pagina, tamanho, total, itens);
    }

    [HttpGet("{id:guid}"), EndpointSummary("Consultar uma trilha com região e dificuldade")]
    [ProducesResponseType<CaminhadaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CaminhadaDto>> Obter(Guid id, CancellationToken ct)
    {
        var dto = await PorId(id, ct);
        return dto is null ? NotFound() : dto;
    }

    [HttpPost, EndpointSummary("Cadastrar uma trilha")]
    [ProducesResponseType<CaminhadaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CaminhadaDto>> Criar(DadosCaminhada dados, CancellationToken ct)
    {
        await ValidarReferencias(dados, ct);
        if (!ModelState.IsValid) return ValidationProblem();

        var caminhada = new Caminhada
        {
            Nome = dados.Nome.Trim(),
            Descricao = dados.Descricao.Trim(),
            DistanciaEmKm = dados.DistanciaEmKm,
            ImagemCaminhadaUrl = dados.ImagemCaminhadaUrl,
            RegiaoId = dados.RegiaoId,
            DificuldadeId = dados.DificuldadeId
        };
        db.Caminhadas.Add(caminhada);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obter), new { caminhada.Id }, await PorId(caminhada.Id, ct));
    }

    [HttpPut("{id:guid}"), EndpointSummary("Atualizar uma trilha")]
    [ProducesResponseType<CaminhadaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CaminhadaDto>> Atualizar(Guid id, DadosCaminhada dados, CancellationToken ct)
    {
        var caminhada = await db.Caminhadas.FindAsync([id], ct);
        if (caminhada is null) return NotFound();
        await ValidarReferencias(dados, ct);
        if (!ModelState.IsValid) return ValidationProblem();

        caminhada.Nome = dados.Nome.Trim();
        caminhada.Descricao = dados.Descricao.Trim();
        caminhada.DistanciaEmKm = dados.DistanciaEmKm;
        caminhada.ImagemCaminhadaUrl = dados.ImagemCaminhadaUrl;
        caminhada.RegiaoId = dados.RegiaoId;
        caminhada.DificuldadeId = dados.DificuldadeId;
        await db.SaveChangesAsync(ct);
        return Ok(await PorId(id, ct));
    }

    [HttpDelete("{id:guid}"), EndpointSummary("Excluir uma trilha")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        var excluidas = await db.Caminhadas.Where(c => c.Id == id).ExecuteDeleteAsync(ct);
        return excluidas == 0 ? NotFound() : NoContent();
    }

    private async Task ValidarReferencias(DadosCaminhada dados, CancellationToken ct)
    {
        if (!await db.Regioes.AnyAsync(r => r.Id == dados.RegiaoId, ct))
            ModelState.AddModelError(nameof(dados.RegiaoId), "Região inexistente.");
        if (!await db.Dificuldades.AnyAsync(d => d.Id == dados.DificuldadeId, ct))
            ModelState.AddModelError(nameof(dados.DificuldadeId), "Dificuldade inexistente.");
    }

    private Task<CaminhadaDto?> PorId(Guid id, CancellationToken ct) =>
        Projetar(db.Caminhadas.Where(c => c.Id == id)).SingleOrDefaultAsync(ct);

    private static IQueryable<CaminhadaDto> Projetar(IQueryable<Caminhada> consulta) =>
        consulta.Select(c => new CaminhadaDto(c.Id, c.Nome, c.Descricao, c.DistanciaEmKm, c.ImagemCaminhadaUrl,
            new RegiaoDto(c.Regiao.Id, c.Regiao.Sigla, c.Regiao.Nome, c.Regiao.ImagemUrl),
            new DificuldadeDto(c.Dificuldade.Id, c.Dificuldade.Nome)));
}
