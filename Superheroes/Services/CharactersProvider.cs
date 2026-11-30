namespace Superheroes.Services;

internal class CharactersProvider(HttpClient client) : ICharactersProvider
{
    private const string CharactersUri = "https://s3.eu-west-2.amazonaws.com/build-circle/characters.json";

    async Task<CharactersResponse> ICharactersProvider.GetCharactersAsync(CancellationToken ct)
    {
        return await client.GetFromJsonAsync<CharactersResponse>(CharactersUri, ct)
            ?? throw new JsonException("Characters response was null.");
    }
}
