using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NZWalksDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("NZWalksConnectionString")));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ConflitoDeDadosHandler>();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new()
{
    Title = "NZWalks",
    Version = "v1",
    Description = "Catálogo de trilhas da Nova Zelândia. Consulte as caminhadas para conhecer " +
                  "os dados de exemplo. Para cadastrar uma trilha, use os IDs de região e dificuldade."
}));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<NZWalksDbContext>().Database.MigrateAsync();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "NZWalks | API de trilhas";
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "NZWalks v1");
        options.DefaultModelsExpandDepth(-1);
    });
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.Run();

public partial class Program;
