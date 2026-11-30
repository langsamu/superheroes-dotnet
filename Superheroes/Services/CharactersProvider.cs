namespace Superheroes.Services;

internal class CharactersProvider(HttpClient client, HybridCache cache, ILogger<CharactersProvider> logger) : ICharactersProvider
{
    private const string CharactersUri = "https://s3.eu-west-2.amazonaws.com/build-circle/characters.json";

    // TODO: Make configurable
    private static readonly HybridCacheEntryOptions CacheOptions = new()
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(5)
    };

    async Task<CharactersResponse> ICharactersProvider.GetCharactersAsync(CancellationToken ct) =>
        await cache.GetOrCreateAsync(CharactersUri, Activity.Current, FetchAsync, CacheOptions, cancellationToken: ct);

    private async ValueTask<CharactersResponse> FetchAsync(Activity? caller, CancellationToken ct)
    {
        Activity.Current ??= caller;
        logger.FetchingCharacters(CharactersUri);

        var characters = await client.GetFromJsonAsync<CharactersResponse>(CharactersUri, ct)
            ?? throw new JsonException("Characters response was null.");

        logger.CharactersFetched(characters.Items.Count);

        return characters;
    }
}
