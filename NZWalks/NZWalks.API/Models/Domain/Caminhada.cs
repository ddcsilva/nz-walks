namespace NZWalks.API.Models.Domain
{
    public class Caminhada
    {
        public Guid Id { get; set; }
        public required string Nome { get; set; }
        public required string Descricao { get; set; }
        public double DistanciaEmKm { get; set; }
        public string? ImagemCaminhadaUrl { get; set; }
        public Guid DificuldadeId { get; set; }
        public Guid RegiaoId { get; set; }

        // Propriedades de navegação
        public Dificuldade Dificuldade { get; set; } = null!;
        public Regiao Regiao { get; set; } = null!;
    }
}