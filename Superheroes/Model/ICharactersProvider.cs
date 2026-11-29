namespace Superheroes.Model;

public interface ICharactersProvider
{
    Task<CharactersResponse> GetCharactersAsync(CancellationToken ct);
}
