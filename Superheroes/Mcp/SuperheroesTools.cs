namespace Superheroes.Mcp;

[McpServerToolType]
internal class SuperheroesTools(IHttpClientFactory httpClientFactory, ILogger<SuperheroesTools> logger)
{
    public const string HttpClientName = nameof(SuperheroesTools);

    public static Uri? ServerAddress(IServiceProvider services)
    {
        if (services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()?.Addresses.FirstOrDefault() is not { } address)
        {
            return null;
        }

        var builder = new UriBuilder(address.Replace("://+", "://localhost").Replace("://*", "://localhost"));

        if (builder.Host is "[::]" or "0.0.0.0")
        {
            builder.Host = "localhost";
        }

        return builder.Uri;
    }

    [McpServerTool(Name = "battle", ReadOnly = true, UseStructuredContent = true)]
    [Description("Battle a hero against a villain and return the winner. A hero loses one point when the villain is its weakness.")]
    public Task<CharacterResponse> BattleAsync(
        [Description("Name of the hero, for example Batman.")] string hero,
        [Description("Name of the villain, for example Joker.")] string villain,
        CancellationToken ct)
    {
        return GetAsync<CharacterResponse>($"battle?hero={Uri.EscapeDataString(hero)}&villain={Uri.EscapeDataString(villain)}", ct);
    }

    [McpServerTool(Name = "list_heroes", ReadOnly = true, UseStructuredContent = true)]
    [Description("List all heroes.")]
    public Task<CharacterResponse[]> ListHeroesAsync(CancellationToken ct)
    {
        return GetAsync<CharacterResponse[]>("heroes", ct);
    }

    private async Task<T> GetAsync<T>(string uri, CancellationToken ct)
    {
        using var response = await httpClientFactory.CreateClient(HttpClientName).GetAsync(uri, ct);

        if (response.IsSuccessStatusCode)
        {
            logger.ToolRequestSucceeded(uri);

            return (await response.Content.ReadFromJsonAsync<T>(ct))!;
        }

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(ct);
        var errors = problem?.Errors.SelectMany(error => error.Value).ToArray() ?? [];

        var error = errors.Length > 0 ? string.Join(" ", errors) : problem?.Detail ?? problem?.Title ?? response.ReasonPhrase ?? "The request failed.";

        logger.ToolRequestFailed(uri, (int)response.StatusCode, error);

        throw new McpException(error);
    }
}
