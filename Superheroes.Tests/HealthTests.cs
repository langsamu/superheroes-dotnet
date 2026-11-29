namespace Superheroes.Tests;

public class HealthTests
{
    [Fact(DisplayName = "Liveness is healthy without checking dependencies")]
    public async Task LiveIsHealthy()
    {
        var charactersProvider = new FakeCharactersProvider();

        using var factory = new SuperheroesFactory(charactersProvider);

        charactersProvider.FakeException(new HttpRequestException());

        var response = await factory.CreateClient().GetAsync("health/live", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldBe("Healthy");
    }
}
