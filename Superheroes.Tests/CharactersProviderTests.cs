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

    private static WebApplicationFactory<Program> CreateFactory(CharactersHandler handler)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.ConfigureHttpClientDefaults(httpClient => httpClient.ConfigurePrimaryHttpMessageHandler(() => handler))));
    }

    private class CharactersHandler : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;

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
