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
        content.ShouldNotContain("health");
    }

    [Fact(DisplayName = "OpenAPI has a title, a description and tag descriptions")]
    public async Task DescribesDocumentAndTags()
    {
        using var factory = new SuperheroesFactory(new FakeCharactersProvider());

        var client = factory.CreateClient();

        using var document = await JsonDocument.ParseAsync(await client.GetStreamAsync("openapi/v1.json", TestContext.Current.CancellationToken), cancellationToken: TestContext.Current.CancellationToken);

        var root = document.RootElement;
        root.GetProperty("info").GetProperty("title").GetString().ShouldBe("Superheroes API");
        root.GetProperty("info").GetProperty("description").GetString().ShouldNotBeNullOrEmpty();
        root.GetProperty("tags").EnumerateArray().ShouldAllBe(tag => !string.IsNullOrEmpty(tag.GetProperty("description").GetString()));
    }

    [Fact(DisplayName = "Swagger UI is served")]
    public async Task ServesUi()
    {
        using var factory = new SuperheroesFactory(new FakeCharactersProvider());

        var client = factory.CreateClient();

        var response = await client.GetAsync("swagger", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("text/html");
    }

    [Theory(DisplayName = "OpenAPI describes character parameters as required names")]
    [InlineData("Hero")]
    [InlineData("Villain")]
    public async Task DescribesCharacterParametersAsRequiredNames(string name)
    {
        using var factory = new SuperheroesFactory(new FakeCharactersProvider());

        var client = factory.CreateClient();

        using var document = await JsonDocument.ParseAsync(await client.GetStreamAsync("openapi/v1.json", TestContext.Current.CancellationToken), cancellationToken: TestContext.Current.CancellationToken);

        var parameter = document.RootElement
            .GetProperty("paths").GetProperty("/battle").GetProperty("get").GetProperty("parameters")
            .EnumerateArray().Single(p => p.GetProperty("name").GetString() == name);

        parameter.GetProperty("required").GetBoolean().ShouldBeTrue();
        parameter.GetProperty("schema").GetProperty("type").GetString().ShouldBe("string");
    }
}
