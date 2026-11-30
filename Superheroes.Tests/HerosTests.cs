namespace Superheroes.Tests;

public class HerosTests
{
    [Fact(DisplayName = "Only heroes are listed")]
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
                    Name = "Superman",
                    Score = 9.6,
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
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var heroes = await response.Content.ReadFromJsonAsync<CharacterResponse[]>(TestContext.Current.CancellationToken);

        heroes!.Select(h => h.Name).ShouldBe(["Batman", "Superman"]);
    }

    [Fact(DisplayName = "Failed characters request returns 502")]
    public async Task ReturnsBadGatewayWhenRequestFails()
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

        charactersProvider.FakeException(new HttpRequestException());

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
    }

    [Fact(DisplayName = "Timed-out characters request returns 504")]
    public async Task ReturnsGatewayTimeoutWhenRequestTimesOut()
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

        charactersProvider.FakeException(new TaskCanceledException("timeout", new TimeoutException()));

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.GatewayTimeout);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
    }

    [Fact(DisplayName = "Malformed characters response returns 502")]
    public async Task ReturnsBadGatewayWhenResponseIsMalformed()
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

        charactersProvider.FakeException(new JsonException());

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
    }
}
