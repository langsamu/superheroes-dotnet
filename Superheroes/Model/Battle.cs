namespace Superheroes.Model;

public class Battle
{
    [Required]
    public required CharacterResponse Hero { get; set; }

    [Required]
    public required CharacterResponse Villain { get; set; }
}
