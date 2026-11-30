namespace Superheroes.Tests;

public class HerosTests
{
    [Fact(DisplayName = "Heroes lists only heroes")]
    public async Task CanGetHeros()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        var client = factory.CreateClient();

        charactersProvider.FakeResponse(new CharactersResponse
        {
            Items =
            [
                new CharacterResponse
                {
                    Name = "Batman",
                    Score = 8.3,
                    Type = CharacterType.Hero
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = CharacterType.Villain
                }
            ]
        });

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);

        var heroes = await response.Content.ReadFromJsonAsync<CharacterResponse[]>(TestContext.Current.CancellationToken);

        heroes!.Select(h => h.Name).ShouldBe(["Batman"]);
    }
}
