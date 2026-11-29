namespace Superheroes.Tests;

public class CharactersProviderTests
{
    [Fact(DisplayName = "Characters are fetched once for repeated battles")]
    public async Task FetchesCharactersOnce()
    {
        var handler = new CharactersHandler();

        using var factory = CreateFactory(handler);

        var client = factory.CreateClient();

        await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        handler.Calls.ShouldBe(1);
    }

    [Fact(DisplayName = "Failed fetches are not cached")]
    public async Task DoesNotCacheFailures()
    {
        var handler = new CharactersHandler { FailFirst = true };

        using var factory = CreateFactory(handler);

        var client = factory.CreateClient();

        var failed = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);
        var response = await client.GetAsync("battle?hero=Batman&villain=Joker", TestContext.Current.CancellationToken);

        failed.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        handler.Calls.ShouldBe(2);
    }

    private static WebApplicationFactory<Program> CreateFactory(CharactersHandler handler)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.ConfigureHttpClientDefaults(httpClient => httpClient.ConfigurePrimaryHttpMessageHandler(() => handler))));
    }

    private class CharactersHandler : HttpMessageHandler
    {
        public int Calls { get; private set; }

        public bool FailFirst { get; init; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;

            if (FailFirst && Calls == 1)
            {
                throw new HttpRequestException();
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new
                {
                    items = new object[]
                    {
                        new { name = "Batman", score = 8.3, type = "hero" },
                        new { name = "Joker", score = 8.2, type = "villain" }
                    }
                })
            });
        }
    }
}
