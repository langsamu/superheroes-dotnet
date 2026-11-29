namespace Superheroes.Tests;

public class OpenApiTests
{
    [Fact(DisplayName = "OpenAPI describes both endpoints")]
    public async Task DescribesEndpoints()
    {
        using var factory = new SuperheroesFactory(new FakeCharactersProvider());

        var client = factory.CreateClient();

        var response = await client.GetAsync("openapi/v1.json", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        content.ShouldContain("\"/battle\"");
        content.ShouldContain("\"/heroes\"");
    }
}
