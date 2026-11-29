namespace Superheroes.Model;

public class CharactersResponse
{
    public required IReadOnlyList<CharacterResponse> Items { get; init; }
}
