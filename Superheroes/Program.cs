var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddOperationTransformer<CharacterParameterTransformer>().AddDocumentTransformer<DocumentInfoTransformer>());
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddHybridCache();
builder.Services.AddHttpClient<ICharactersProvider, CharactersProvider>();
builder.Services.AddSingleton<BattleMetrics>();
builder.Services.AddHealthChecks()
    .AddCheck<CharactersHealthCheck>("characters", tags: ["ready"]);
builder.Services.AddHttpClient(SuperheroesTools.HttpClientName, (services, client) =>
{
    client.BaseAddress = SuperheroesTools.ServerAddress(services) ?? client.BaseAddress;
    client.DefaultRequestHeaders.Add(BattleMetrics.ChannelHeader, BattleMetrics.McpChannel);
});
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<SuperheroesTools>();

var openTelemetry = builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(builder.Environment.ApplicationName))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddMeter(BattleMetrics.MeterName)
        .AddMeter("Experimental.ModelContextProtocol"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("Experimental.ModelContextProtocol"))
    .WithLogging(_ => { }, options =>
    {
        options.IncludeFormattedMessage = true;
        options.IncludeScopes = true;
    });

if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is not null)
{
    openTelemetry.UseOtlpExporter();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Superheroes"));
app.MapControllers();
app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new() { Predicate = check => check.Tags.Contains("ready") });
app.MapMcp("/mcp");

app.Run();
