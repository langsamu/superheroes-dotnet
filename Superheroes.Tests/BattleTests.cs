namespace Superheroes.Tests;

public class BattleTests
{
    [Fact(DisplayName = "Can get heroes")]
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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var character = await response.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);

        character!.Name.ShouldBe("Batman");
    }

    [Fact(DisplayName = "Hero loses a point against its weakness")]
    public async Task HeroLosesPointAgainstWeakness()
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
                    Type = CharacterType.Hero,
                    Weakness = "Joker"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = CharacterType.Villain
                }
            ]
        });

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var character = await response.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);

        character!.Name.ShouldBe("Joker");
    }

    [Fact(DisplayName = "Weakness does not build up across battles")]
    public async Task DoesNotAccumulateWeaknessAcrossBattles()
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
                    Score = 9.5,
                    Type = CharacterType.Hero,
                    Weakness = "Joker"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = CharacterType.Villain
                }
            ]
        });

        await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        var character = await response.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);

        character!.Name.ShouldBe("Batman");
    }

    [Theory(DisplayName = "Unknown character returns 400")]
    [InlineData("Unknown", "Joker", "Hero", Label = "unknown hero")]
    [InlineData("Batman", "Unknown", "Villain", Label = "unknown villain")]
    public async Task ReturnsBadRequestForUnknownCharacter(string hero, string villain, string field)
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

        var response = await client.GetAsync($"battle?hero={hero}&villain={villain}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

        problem!.Errors[field].ShouldBe(["Unknown character 'Unknown'."]);
    }

    [Theory(DisplayName = "Character of the wrong type returns 400")]
    [InlineData("Joker", "Joker", "Hero", Label = "villain as hero")]
    [InlineData("Batman", "Batman", "Villain", Label = "hero as villain")]
    [InlineData("Joker", "Batman", "Hero", Label = "swapped, hero error")]
    [InlineData("Joker", "Batman", "Villain", Label = "swapped, villain error")]
    public async Task ReturnsBadRequestForWrongCharacterType(string hero, string villain, string field)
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

        var response = await client.GetAsync($"battle?hero={hero}&villain={villain}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

        problem!.Errors[field].ShouldBe([$"Must be a {field}"]);
    }

    [Theory(DisplayName = "Missing character returns 400")]
    [InlineData("battle?villain=Joker", "Hero", Label = "no hero")]
    [InlineData("battle?hero=Batman", "Villain", Label = "no villain")]
    [InlineData("battle", "Hero", Label = "neither, hero error")]
    [InlineData("battle", "Villain", Label = "neither, villain error")]
    public async Task ReturnsBadRequestForMissingCharacter(string uri, string field)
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

        var response = await client.GetAsync(uri, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

        problem!.Errors[field].ShouldBe([$"A value for the '{field}' parameter or property was not provided."]);
    }

    [Fact(DisplayName = "Unavailable character data returns 502")]
    public async Task ReturnsBadGatewayWhenCharactersUnavailable()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        var client = factory.CreateClient();

        charactersProvider.FakeException(new HttpRequestException());

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
    }

    [Fact(DisplayName = "Invalid character data returns 502")]
    public async Task ReturnsBadGatewayWhenCharactersInvalid()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        var client = factory.CreateClient();

        charactersProvider.FakeException(new System.Text.Json.JsonException());

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
    }

    [Fact(DisplayName = "Character data timeout returns 504")]
    public async Task ReturnsGatewayTimeoutWhenCharactersTimeOut()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        var client = factory.CreateClient();

        charactersProvider.FakeException(new TaskCanceledException(null, new TimeoutException()));

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.GatewayTimeout);
    }


    [Theory(DisplayName = "Equal scores return 501")]
    [InlineData(8.5, null, Label = "equal scores")]
    [InlineData(9.5, "Joker", Label = "equal after weakness")]
    public async Task ReturnsNotImplementedForTie(double heroScore, string? weakness)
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
                    Score = heroScore,
                    Type = CharacterType.Hero,
                    Weakness = weakness
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.5,
                    Type = CharacterType.Villain
                }
            ]
        });

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotImplemented);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        problem!.Detail.ShouldBe("Batman and Joker have equal scores, and ties are not implemented.");
    }

    [Fact(DisplayName = "Slightly higher score wins")]
    public async Task SlightlyHigherScoreWins()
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
                    Score = 8.5000001,
                    Type = CharacterType.Hero
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.5,
                    Type = CharacterType.Villain
                }
            ]
        });

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        var character = await response.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);

        character!.Name.ShouldBe("Batman");
    }

    [Fact(DisplayName = "POST returns 405")]
    public async Task ReturnsMethodNotAllowedForPost()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        var client = factory.CreateClient();

        var response = await client.PostAsync("battle?hero=Batman&villain=Joker", null, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.MethodNotAllowed);
    }

    [Fact(DisplayName = "Battles do not reuse characters from earlier battles")]
    public async Task DoesNotReuseCharactersFromPreviousBattle()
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

        await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        var response = await client.GetAsync("battle?hero=Unknown&villain=Joker", TestContext.Current.CancellationToken);

        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        content.ShouldNotContain("Batman");
    }
}
