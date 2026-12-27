using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data;

public class NZWalksDbContext(DbContextOptions<NZWalksDbContext> options) : DbContext(options)
{
    public DbSet<Dificuldade> Dificuldades => Set<Dificuldade>();
    public DbSet<Regiao> Regioes => Set<Regiao>();
    public DbSet<Caminhada> Caminhadas => Set<Caminhada>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Regiao>().HasIndex(r => r.Sigla).IsUnique();
        modelBuilder.Entity<Caminhada>().HasOne(c => c.Regiao)
            .WithMany().HasForeignKey(c => c.RegiaoId).OnDelete(DeleteBehavior.Restrict);

        var facil = new Dificuldade { Id = new("10000000-0000-0000-0000-000000000001"), Nome = "Fácil" };
        var moderada = new Dificuldade { Id = new("10000000-0000-0000-0000-000000000002"), Nome = "Moderada" };
        var dificil = new Dificuldade { Id = new("10000000-0000-0000-0000-000000000003"), Nome = "Difícil" };
        modelBuilder.Entity<Dificuldade>().HasData(facil, moderada, dificil);

        var otago = new Regiao { Id = new("20000000-0000-0000-0000-000000000001"), Sigla = "OTA", Nome = "Otago" };
        var canterbury = new Regiao { Id = new("20000000-0000-0000-0000-000000000002"), Sigla = "CAN", Nome = "Canterbury" };
        modelBuilder.Entity<Regiao>().HasData(otago, canterbury);

        modelBuilder.Entity<Caminhada>().HasData(
            new Caminhada
            {
                Id = new("30000000-0000-0000-0000-000000000001"),
                Nome = "Lake Hayes Walkway",
                Descricao = "Trecho à beira do lago Hayes.",
                DistanciaEmKm = 3.2,
                DificuldadeId = facil.Id,
                RegiaoId = otago.Id
            },
            new Caminhada
            {
                Id = new("30000000-0000-0000-0000-000000000002"),
                Nome = "Hooker Valley Track",
                Descricao = "Travessia do vale com vista para o Aoraki.",
                DistanciaEmKm = 10,
                DificuldadeId = moderada.Id,
                RegiaoId = canterbury.Id
            },
            new Caminhada
            {
                Id = new("30000000-0000-0000-0000-000000000003"),
                Nome = "Roys Peak Track",
                Descricao = "Subida com vista para o lago Wānaka.",
                DistanciaEmKm = 16,
                DificuldadeId = dificil.Id,
                RegiaoId = otago.Id
            });
    }
}
