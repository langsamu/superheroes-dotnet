namespace Superheroes.OpenApi;

internal class CharacterParameterTransformer : IOpenApiOperationTransformer
{
    Task IOpenApiOperationTransformer.TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken _)
    {
        var names = context.Description.ParameterDescriptions
            .Where(description => description.Type == typeof(CharacterResponse))
            .Select(description => description.Name);

        foreach (var parameter in operation.Parameters?.OfType<OpenApiParameter>().Where(parameter => names.Contains(parameter.Name)) ?? [])
        {
            parameter.Schema = new OpenApiSchema { Type = JsonSchemaType.String };
        }

        return Task.CompletedTask;
    }
}
