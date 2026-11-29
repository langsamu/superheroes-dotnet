namespace Superheroes;

public class CharacterResponse
{
    public required string Name { get; set; }

    public double Score { get; set; }

    public required string Type { get; set; }

    public string? Weakness { get; set; }
}
