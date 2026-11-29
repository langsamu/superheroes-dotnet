namespace Superheroes.Model;

public class Battle
{
    [Required]
    [CharacterType(CharacterType.Hero)]
    public required CharacterResponse Hero { get; set; }

    [Required]
    [CharacterType(CharacterType.Villain)]
    public required CharacterResponse Villain { get; set; }
}
