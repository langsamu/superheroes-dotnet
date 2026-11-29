var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddOperationTransformer<CharacterParameterTransformer>().AddDocumentTransformer<DocumentInfoTransformer>());
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddHybridCache();
builder.Services.AddHttpClient<ICharactersProvider, CharactersProvider>();
builder.Services.AddSingleton<BattleMetrics>();
builder.Services.AddHttpClient(SuperheroesTools.HttpClientName, (services, client) =>
{
    client.BaseAddress = SuperheroesTools.ServerAddress(services) ?? client.BaseAddress;
});
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<SuperheroesTools>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Superheroes"));
app.MapControllers();
app.MapMcp("/mcp");

app.Run();
