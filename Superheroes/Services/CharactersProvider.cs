namespace Superheroes.Services;

internal class CharactersProvider(HttpClient client) : ICharactersProvider
{
    private const string CharactersUri = "https://s3.eu-west-2.amazonaws.com/build-circle/characters.json";

    public async Task<CharactersResponse> GetCharacters()
    {
        return await client.GetFromJsonAsync<CharactersResponse>(CharactersUri)
            ?? throw new JsonException("Characters response was null.");
    }
}
