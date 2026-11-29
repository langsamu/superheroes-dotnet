namespace Superheroes.Model;

public class Battle
{
    /// <summary>Name of the hero.</summary>
    /// <example>Batman</example>
    [BindRequired]
    [CharacterType(CharacterType.Hero)]
    public required CharacterResponse Hero { get; set; }

    /// <summary>Name of the villain.</summary>
    /// <example>Joker</example>
    [BindRequired]
    [CharacterType(CharacterType.Villain)]
    public required CharacterResponse Villain { get; set; }
}
