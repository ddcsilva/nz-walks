namespace NZWalks.API.Models.Domain
{
    public class Regiao
    {
        public Guid Id { get; set; }
        public required string Sigla { get; set; }
        public required string Nome { get; set; }
        public string? ImagemUrl { get; set; }
    }
}