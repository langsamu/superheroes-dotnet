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
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Superman",
                    Score = 9.6,
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = "villain"
                }
            ]
        });

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseJson = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var responseArray = JsonConvert.DeserializeObject<JArray>(responseJson);

        responseArray!.Select(h => h.Value<string>("name")).ShouldBe(["Batman", "Superman"]);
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
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = "villain"
                }
            ]
        });

        charactersProvider.FakeException(new HttpRequestException());

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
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
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = "villain"
                }
            ]
        });

        charactersProvider.FakeException(new TaskCanceledException("timeout", new TimeoutException()));

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.GatewayTimeout);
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
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = "villain"
                }
            ]
        });

        charactersProvider.FakeException(new JsonReaderException());

        var response = await client.GetAsync("heroes", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
    }
}
