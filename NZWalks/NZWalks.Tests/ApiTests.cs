using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using NZWalks.API.Models.DTO;
using Xunit;

namespace NZWalks.Tests;

public class ApiTests : WebApplicationFactory<Program>
{
    private readonly string _arquivo = Path.Combine(Path.GetTempPath(), $"nzwalks-{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:NZWalksConnectionString", $"Data Source={_arquivo};Pooling=False");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        File.Delete(_arquivo);
    }

    [Fact]
    public async Task CatalogoFiltraOrdenaEPaginaAntesDeRetornarOsItens()
    {
        using var api = CreateClient();
        var pagina = await api.GetFromJsonAsync<Pagina<CaminhadaDto>>("/api/caminhadas?tamanho=1&pagina=2");
        Assert.Equal(3, pagina!.Total);
        var trilha = Assert.Single(pagina.Itens);
        Assert.Equal("Hooker Valley Track", trilha.Nome);

        var filtro = $"/api/caminhadas?ateKm=10&regiaoId={trilha.Regiao.Id}&dificuldadeId={trilha.Dificuldade.Id}";
        var filtrada = await api.GetFromJsonAsync<Pagina<CaminhadaDto>>(filtro);
        Assert.Equal(trilha, Assert.Single(filtrada!.Itens));
        var curta = await api.GetFromJsonAsync<Pagina<CaminhadaDto>>("/api/caminhadas?ateKm=5");
        Assert.Equal(3.2, Assert.Single(curta!.Itens).DistanciaEmKm);
    }

    [Fact]
    public async Task CadastroCompletoPreservaVinculosEAceitaExclusaoNaOrdemCorreta()
    {
        using var api = CreateClient();
        var niveis = await api.GetFromJsonAsync<DificuldadeDto[]>("/api/dificuldades");
        var nivel = Assert.Single(niveis!, d => d.Nome == "Fácil");
        var criada = await api.PostAsJsonAsync("/api/regioes", new { sigla = "wgn", nome = " Wellington " });
        Assert.Equal(HttpStatusCode.Created, criada.StatusCode);
        var urlRegiao = criada.Headers.Location!;
        var regiao = await api.GetFromJsonAsync<RegiaoDto>(urlRegiao);
        Assert.Equal("WGN", regiao!.Sigla);
        Assert.Equal("Wellington", regiao.Nome);

        var dados = new
        {
            nome = "Mirante",
            descricao = "Vista do porto",
            distanciaEmKm = 3,
            regiaoId = regiao.Id,
            dificuldadeId = nivel.Id
        };
        var nova = await api.PostAsJsonAsync("/api/caminhadas", dados);
        Assert.Equal(HttpStatusCode.Created, nova.StatusCode);
        var url = nova.Headers.Location!;
        var trilha = await api.GetFromJsonAsync<CaminhadaDto>(url);
        Assert.Equal(regiao, trilha!.Regiao);
        Assert.Equal(nivel, trilha.Dificuldade);
        Assert.Equal(HttpStatusCode.Conflict, (await api.DeleteAsync(urlRegiao)).StatusCode);

        var edicao = await api.PutAsJsonAsync(urlRegiao, new { sigla = "WGN", nome = "Greater Wellington" });
        Assert.Equal(HttpStatusCode.OK, edicao.StatusCode);
        var alterada = await api.PutAsJsonAsync(url, dados with { distanciaEmKm = 5 });
        Assert.Equal(HttpStatusCode.OK, alterada.StatusCode);
        var salva = await api.GetFromJsonAsync<CaminhadaDto>(url);
        Assert.Equal(5, salva!.DistanciaEmKm);
        Assert.Equal("Greater Wellington", salva.Regiao.Nome);

        Assert.Equal(HttpStatusCode.NoContent, (await api.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await api.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await api.DeleteAsync(urlRegiao)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await api.GetAsync(urlRegiao)).StatusCode);
    }

    [Fact]
    public async Task SiglaNaoPodeSerDuplicadaMesmoEmMinusculas()
    {
        using var api = CreateClient();
        var resposta = await api.PostAsJsonAsync("/api/regioes", new { sigla = "ota", nome = "Nova" });
        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task CadastroComReferenciasInexistentesInformaAmbosOsCampos()
    {
        using var api = CreateClient();
        var resposta = await api.PostAsJsonAsync("/api/caminhadas", new
        {
            nome = "Trilha",
            descricao = "Teste",
            distanciaEmKm = 8,
            regiaoId = Guid.NewGuid(),
            dificuldadeId = Guid.NewGuid()
        });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var erros = (await resposta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.True(erros.TryGetProperty("RegiaoId", out _));
        Assert.True(erros.TryGetProperty("DificuldadeId", out _));
    }

    [Theory]
    [InlineData("pagina=0")]
    [InlineData("tamanho=101")]
    [InlineData("ateKm=-2")]
    public async Task FiltroInvalidoRetornaProblemaDeValidacao(string filtro)
    {
        using var api = CreateClient();
        var resposta = await api.GetAsync("/api/caminhadas?" + filtro);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task SwaggerDocumentaSucessoDeCadaOperacao()
    {
        using var api = CreateClient();
        var documento = await api.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var rotas = documento.GetProperty("paths").EnumerateObject();
        Assert.NotEmpty(rotas);
        foreach (var rota in rotas)
            foreach (var metodo in rota.Value.EnumerateObject())
            {
                var respostas = metodo.Value.GetProperty("responses");
                Assert.Contains(respostas.EnumerateObject(), r => r.Name.StartsWith('2'));
            }
    }
}
