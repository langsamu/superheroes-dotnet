namespace Superheroes.Tests;

public class LoggingTests
{
    [Fact(DisplayName = "Logs the battle decisions at debug level only")]
    public async Task LogsBattleAtDebug()
    {
        var records = await BattleAsync("battle?hero=Batman&villain=Joker", weakness: "Joker");

        records.ShouldContain(record => record.Level == LogLevel.Debug && record.Message.Contains("Batman loses a point against Joker"));
        records.ShouldContain(record => record.Level == LogLevel.Debug && record.Message.Contains("Joker wins"));
        records.ShouldNotContain(record => record.Level >= LogLevel.Information);
    }

    [Fact(DisplayName = "Logs an unknown character at debug level")]
    public async Task LogsUnknownCharacter()
    {
        var records = await BattleAsync("battle?hero=Nobody&villain=Joker");

        records.ShouldContain(record => record.Level == LogLevel.Debug && record.Message.Contains("Unknown Hero 'Nobody'"));
    }

    [Fact(DisplayName = "Logs unavailable character data as a warning with the exception")]
    public async Task LogsUnavailableData()
    {
        var records = await BattleAsync("battle?hero=Batman&villain=Joker", exception: new HttpRequestException());

        records.ShouldContain(record => record.Level == LogLevel.Warning && record.Exception is HttpRequestException);
    }

    private static async Task<IReadOnlyList<FakeLogRecord>> BattleAsync(string uri, string? weakness = null, Exception? exception = null)
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        using var loggingFactory = factory.WithWebHostBuilder(builder => builder.ConfigureLogging(logging => logging.AddFakeLogging()));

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
                    new CharacterResponse { Name = "Batman", Score = 8.3, Type = CharacterType.Hero, Weakness = weakness },
                    new CharacterResponse { Name = "Joker", Score = 8.2, Type = CharacterType.Villain }
                ]
            });
        }

        await loggingFactory.CreateClient().GetAsync(uri, TestContext.Current.CancellationToken);

        return loggingFactory.Services.GetFakeLogCollector().GetSnapshot()
            .Where(record => record.Category?.StartsWith("Superheroes.", StringComparison.Ordinal) == true)
            .ToList();
    }
}
