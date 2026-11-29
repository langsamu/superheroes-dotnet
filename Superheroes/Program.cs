var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddOperationTransformer<CharacterParameterTransformer>());
builder.Services.AddHybridCache();
builder.Services.AddHttpClient<ICharactersProvider, CharactersProvider>();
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
