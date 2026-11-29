namespace Superheroes.Services;

internal class CharactersProvider(HttpClient client) : ICharactersProvider
{
    private const string CharactersUri = "https://s3.eu-west-2.amazonaws.com/build-circle/characters.json";

    public async Task<CharactersResponse> GetCharacters()
    {
        var response = await client.GetAsync(CharactersUri);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<CharactersResponse>(responseJson)
            ?? throw new JsonException("Characters response was null.");
    }
}
