using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO;

public record DificuldadeDto(Guid Id, string Nome);

public record CaminhadaDto(Guid Id, string Nome, string Descricao, double DistanciaEmKm,
    string? ImagemCaminhadaUrl, RegiaoDto Regiao, DificuldadeDto Dificuldade);

public class DadosCaminhada
{
    [Required, MaxLength(150)]
    public required string Nome { get; init; }

    [Required, MaxLength(2000)]
    public required string Descricao { get; init; }

    [Range(0.01, 10000)]
    public required double DistanciaEmKm { get; init; }

    [Url, MaxLength(2048)]
    public string? ImagemCaminhadaUrl { get; init; }

    public required Guid RegiaoId { get; init; }
    public required Guid DificuldadeId { get; init; }
}

public record Pagina<T>(int PaginaAtual, int Tamanho, int Total, List<T> Itens);
