namespace Superheroes.Model;

public class Battle
{
    [Required]
    public required string Hero { get; set; }

    [Required]
    public required string Villain { get; set; }
}
