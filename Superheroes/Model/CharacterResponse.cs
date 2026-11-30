namespace Superheroes.Model;

[ModelBinder(typeof(CharacterBinder))]
public record CharacterResponse
{
    public required string Name { get; init; }

    public required double Score { get; init; }

    public required CharacterType Type { get; init; }

    public string? Weakness { get; init; }
}
