namespace Superheroes.Model;

public class Battle
{
    [BindRequired]
    [CharacterType(CharacterType.Hero)]
    public required CharacterResponse Hero { get; set; }

    [BindRequired]
    [CharacterType(CharacterType.Villain)]
    public required CharacterResponse Villain { get; set; }
}
