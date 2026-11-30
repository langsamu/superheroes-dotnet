namespace Superheroes.Tests;

public class BattleMetricsTests
{
    [Fact(DisplayName = "Counts a won battle with its characters")]
    public async Task CountsWin()
    {
        var measurement = await BattleAsync("battle?hero=Batman&villain=Joker", heroScore: 8.3);

        measurement.Tags["battle.outcome"].ShouldBe("hero_won");
        measurement.Tags["battle.hero"].ShouldBe("Batman");
        measurement.Tags["battle.villain"].ShouldBe("Joker");
        measurement.Tags["battle.winner"].ShouldBe("Batman");
        measurement.Tags["battle.weakness_applied"].ShouldBe(false);
        measurement.Tags["battle.channel"].ShouldBe("http");
    }

    [Fact(DisplayName = "Counts a battle decided by the weakness")]
    public async Task CountsWeakness()
    {
        var measurement = await BattleAsync("battle?hero=Batman&villain=Joker", heroScore: 8.3, weakness: "Joker");

        measurement.Tags["battle.outcome"].ShouldBe("villain_won");
        measurement.Tags["battle.winner"].ShouldBe("Joker");
        measurement.Tags["battle.weakness_applied"].ShouldBe(true);
    }

    [Fact(DisplayName = "Counts a tie")]
    public async Task CountsTie()
    {
        var measurement = await BattleAsync("battle?hero=Batman&villain=Joker", heroScore: 8.2);

        measurement.Tags["battle.outcome"].ShouldBe("tie");
        measurement.Tags.ShouldNotContainKey("battle.winner");
    }

    [Fact(DisplayName = "Counts a rejected battle with its reasons")]
    public async Task CountsRejection()
    {
        var measurement = await BattleAsync("battle?hero=Joker&villain=Nobody", heroScore: 8.3);

        measurement.Tags["battle.outcome"].ShouldBe("rejected");
        measurement.Tags["battle.hero"].ShouldBe("Joker");
        measurement.Tags["battle.villain"].ShouldBe("unknown");
        measurement.Tags["battle.hero_rejection"].ShouldBe("wrong_type");
        measurement.Tags["battle.villain_rejection"].ShouldBe("unknown");
    }

    [Fact(DisplayName = "Counts a failed battle with its error")]
    public async Task CountsFailure()
    {
        var measurement = await BattleAsync("battle?hero=Batman&villain=Joker", exception: new TaskCanceledException(null, new TimeoutException()));

        measurement.Tags["battle.outcome"].ShouldBe("failed");
        measurement.Tags["battle.hero"].ShouldBe("unknown");
        measurement.Tags["error.type"].ShouldBe("timeout");
    }


    [Fact(DisplayName = "Counts an MCP battle on the MCP channel")]
    public async Task CountsMcpChannel()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        charactersProvider.FakeResponse(new CharactersResponse
        {
            Items =
            [
                new CharacterResponse { Name = "Batman", Score = 8.3, Type = CharacterType.Hero },
                new CharacterResponse { Name = "Joker", Score = 8.2, Type = CharacterType.Villain }
            ]
        });

        using var collector = new MetricCollector<long>(factory.Services.GetRequiredService<IMeterFactory>(), "Superheroes", "superheroes.battles");

        await using var client = await McpTests.CreateClientAsync(factory);

        await client.CallToolAsync("battle", new Dictionary<string, object?> { ["hero"] = "Batman", ["villain"] = "Joker" }, cancellationToken: TestContext.Current.CancellationToken);

        collector.GetMeasurementSnapshot().ShouldHaveSingleItem().Tags["battle.channel"].ShouldBe("mcp");
    }

    private static async Task<CollectedMeasurement<long>> BattleAsync(string uri, double heroScore = 0, string? weakness = null, Exception? exception = null)
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        if (exception is not null)
        {
            charactersProvider.FakeException(exception);
        }
        else
        {
            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items =
                [
                    new CharacterResponse { Name = "Batman", Score = heroScore, Type = CharacterType.Hero, Weakness = weakness },
                    new CharacterResponse { Name = "Joker", Score = 8.2, Type = CharacterType.Villain }
                ]
            });
        }

        using var collector = new MetricCollector<long>(factory.Services.GetRequiredService<IMeterFactory>(), "Superheroes", "superheroes.battles");

        await factory.CreateClient().GetAsync(uri, TestContext.Current.CancellationToken);

        return collector.GetMeasurementSnapshot().ShouldHaveSingleItem();
    }
}
