using System.ComponentModel.DataAnnotations;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Models.DTO;

public record RegiaoDto(Guid Id, string Sigla, string Nome, string? ImagemUrl)
{
    public static RegiaoDto De(Regiao regiao) =>
        new(regiao.Id, regiao.Sigla, regiao.Nome, regiao.ImagemUrl);
}

public class DadosRegiao
{
    [Required, RegularExpression("[a-zA-Z]{3}", ErrorMessage = "Informe uma sigla com três letras.")]
    public required string Sigla { get; init; }

    [Required, MaxLength(100)]
    public required string Nome { get; init; }

    [Url, MaxLength(2048)]
    public string? ImagemUrl { get; init; }
}
