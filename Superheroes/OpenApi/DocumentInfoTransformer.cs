namespace Superheroes.OpenApi;

internal class DocumentInfoTransformer : IOpenApiDocumentTransformer
{
    Task IOpenApiDocumentTransformer.TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken _)
    {
        document.Info.Title = "Superheroes API";
        document.Info.Description = "Battles between superheroes and supervillains, decided by their scores and weaknesses.";

        document.Tags = new HashSet<OpenApiTag>
        {
            new() { Name = "Battle", Description = "Find the winner of a battle between a hero and a villain." },
            new() { Name = "Heroes", Description = "List the heroes." }
        };

        return Task.CompletedTask;
    }
}
