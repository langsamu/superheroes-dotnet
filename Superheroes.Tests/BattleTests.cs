namespace Superheroes.Tests;

public class BattleTests
{
    [Fact(DisplayName = "Hero with the higher score wins")]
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

    [Theory(DisplayName = "Equal scores return 501")]
    [InlineData(8.5, 8.5, null, Label = "equal scores")]
    [InlineData(9.2, 8.2, "Joker", Label = "equal after weakness")]
    public async Task ReturnsNotImplementedForTie(double heroScore, double villainScore, string? weakness)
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
                    Score = villainScore,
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

        var firstResponse = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        firstResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var secondResponse = await client.GetAsync("battle?hero=Superman&villain=Joker", TestContext.Current.CancellationToken);
        var secondResponseJson = await secondResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        secondResponseJson.ShouldNotContain("Batman");
    }

    [Fact(DisplayName = "Hero loses to the villain they are weak against")]
    public async Task HeroLosesToVillainTheyAreWeakAgainst()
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
                    Weakness = "Joker",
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

        character!.Name.ShouldBe("Joker");
    }

    [Fact(DisplayName = "Weakness does not build up across battles")]
    public async Task WeaknessDoesNotBuildUpAcrossBattles()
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
                    Weakness = "Joker",
                    Type = CharacterType.Hero
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8,
                    Type = CharacterType.Villain
                },
                new CharacterResponse
                {
                    Name = "Penguin",
                    Score = 7.5,
                    Type = CharacterType.Villain
                }
            ]
        });

        var first = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        var firstCharacter = await first.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);
        firstCharacter!.Name.ShouldBe("Joker");

        var second = await client.GetAsync("battle?hero=Batman&villain=Penguin", TestContext.Current.CancellationToken);
        var secondCharacter = await second.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);
        secondCharacter!.Name.ShouldBe("Batman");

        var third = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        var thirdCharacter = await third.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);
        thirdCharacter!.Name.ShouldBe("Joker");
    }

    [Theory(DisplayName = "Missing hero or villain returns 400")]
    [InlineData("battle?villain=Joker", "Hero", Label = "no hero")]
    [InlineData("battle?hero=Batman", "Villain", Label = "no villain")]
    [InlineData("battle", "Hero", Label = "neither, hero error")]
    [InlineData("battle", "Villain", Label = "neither, villain error")]
    public async Task ReturnsBadRequestWhenHeroOrVillainIsMissing(string url, string field)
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

        var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

        problem!.Errors[field].ShouldBe([$"A value for the '{field}' parameter or property was not provided."]);
    }

    [Theory(DisplayName = "Unknown character returns 400")]
    [InlineData("battle?hero=Nobody&villain=Joker", "Hero", Label = "unknown hero")]
    [InlineData("battle?hero=Batman&villain=Nobody", "Villain", Label = "unknown villain")]
    [InlineData("battle?hero=Nobody&villain=Nobody", "Hero", Label = "both unknown, hero error")]
    [InlineData("battle?hero=Nobody&villain=Nobody", "Villain", Label = "both unknown, villain error")]
    public async Task ReturnsBadRequestForUnknownCharacters(string url, string field)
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

        var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

        problem!.Errors[field].ShouldBe(["Unknown character 'Nobody'."]);
    }

    [Theory(DisplayName = "Character of the wrong type returns 400")]
    [InlineData("battle?hero=Joker&villain=Batman", "Hero", Label = "swapped, hero error")]
    [InlineData("battle?hero=Joker&villain=Batman", "Villain", Label = "swapped, villain error")]
    [InlineData("battle?hero=Batman&villain=Superman", "Villain", Label = "hero as villain")]
    [InlineData("battle?hero=Joker&villain=Lex%20Luthor", "Hero", Label = "villain as hero")]
    public async Task ReturnsBadRequestForWrongCharacterTypes(string url, string field)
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
                },
                new CharacterResponse
                {
                    Name = "Lex Luthor",
                    Score = 8,
                    Type = CharacterType.Villain
                }
            ]
        });

        var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

        problem!.Errors[field].ShouldBe([$"Must be a {field}"]);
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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
    }

    [Fact(DisplayName = "Superman beats Lex Luthor")]
    public async Task SupermanBeatsLexLuthor()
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
                    Weakness = "Joker",
                    Type = CharacterType.Hero
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = CharacterType.Villain
                },
                new CharacterResponse
                {
                    Name = "Superman",
                    Score = 9.6,
                    Weakness = "Lex Luthor",
                    Type = CharacterType.Hero
                },
                new CharacterResponse
                {
                    Name = "Lex Luthor",
                    Score = 8,
                    Type = CharacterType.Villain
                }
            ]
        });

        var response = await client.GetAsync("battle?hero=Superman&villain=Lex%20Luthor", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var character = await response.Content.ReadFromJsonAsync<CharacterResponse>(TestContext.Current.CancellationToken);

        character!.Name.ShouldBe("Superman");
    }
}
