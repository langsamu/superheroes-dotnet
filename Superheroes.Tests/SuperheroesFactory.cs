namespace Superheroes.Tests;

internal class SuperheroesFactory(ICharactersProvider charactersProvider) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services => services
            .AddSingleton(charactersProvider)
            .ConfigureHttpClientDefaults(httpClient => httpClient
                .ConfigureHttpClient(client => client.BaseAddress = Server.BaseAddress)
                .ConfigurePrimaryHttpMessageHandler(() => Server.CreateHandler())));
    }
}
