namespace Superheroes.Model;

[Description("A hero or a villain.")]
[ModelBinder(typeof(CharacterBinder))]
public record CharacterResponse
{
    [Description("Name of the character.")]
    public required string Name { get; init; }

    [Description("Strength of the character. The higher score wins a battle.")]
    public required double Score { get; init; }

    [Description("Whether the character is a hero or a villain.")]
    public required CharacterType Type { get; init; }

    [Description("Name of the villain that the hero is weak against, if any.")]
    public string? Weakness { get; init; }
}
