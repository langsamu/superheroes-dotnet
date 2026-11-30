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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseJson = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var responseObject = JsonConvert.DeserializeObject<JObject>(responseJson);

        responseObject!.Value<string>("name").ShouldBe("Batman");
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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseJson = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var responseObject = JsonConvert.DeserializeObject<JObject>(responseJson);

        responseObject!.Value<string>("name").ShouldBe("Joker");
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
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8,
                    Type = "villain"
                },
                new CharacterResponse
                {
                    Name = "Penguin",
                    Score = 7.5,
                    Type = "villain"
                }
            ]
        });

        var first = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        var firstObject = JsonConvert.DeserializeObject<JObject>(await first.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        firstObject!.Value<string>("name").ShouldBe("Joker");

        var second = await client.GetAsync("battle?hero=Batman&villain=Penguin", TestContext.Current.CancellationToken);
        var secondObject = JsonConvert.DeserializeObject<JObject>(await second.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        secondObject!.Value<string>("name").ShouldBe("Batman");

        var third = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        var thirdObject = JsonConvert.DeserializeObject<JObject>(await third.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        thirdObject!.Value<string>("name").ShouldBe("Joker");
    }

    [Theory(DisplayName = "Missing hero or villain returns 400")]
    [InlineData("battle", Label = "neither")]
    [InlineData("battle?hero=Batman", Label = "no villain")]
    [InlineData("battle?villain=Joker", Label = "no hero")]
    public async Task ReturnsBadRequestWhenHeroOrVillainIsMissing(string url)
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

        var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory(DisplayName = "Unknown character returns 404")]
    [InlineData("battle?hero=Nobody&villain=Joker", Label = "unknown hero")]
    [InlineData("battle?hero=Batman&villain=Nobody", Label = "unknown villain")]
    [InlineData("battle?hero=Nobody&villain=Nobody", Label = "both unknown")]
    public async Task ReturnsNotFoundForUnknownCharacters(string url)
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

        var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Theory(DisplayName = "Character of the wrong type returns 400")]
    [InlineData("battle?hero=Joker&villain=Batman", Label = "swapped")]
    [InlineData("battle?hero=Batman&villain=Superman", Label = "hero as villain")]
    [InlineData("battle?hero=Joker&villain=Lex%20Luthor", Label = "villain as hero")]
    public async Task ReturnsBadRequestForWrongCharacterTypes(string url)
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
                },
                new CharacterResponse
                {
                    Name = "Lex Luthor",
                    Score = 8,
                    Type = "villain"
                }
            ]
        });

        var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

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

        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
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
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Joker",
                    Score = 8.2,
                    Type = "villain"
                },
                new CharacterResponse
                {
                    Name = "Superman",
                    Score = 9.6,
                    Weakness = "Lex Luthor",
                    Type = "hero"
                },
                new CharacterResponse
                {
                    Name = "Lex Luthor",
                    Score = 8,
                    Type = "villain"
                }
            ]
        });

        var response = await client.GetAsync("battle?hero=Superman&villain=Lex%20Luthor", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var responseJson = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var responseObject = JsonConvert.DeserializeObject<JObject>(responseJson);

        responseObject!.Value<string>("name").ShouldBe("Superman");
    }
}
