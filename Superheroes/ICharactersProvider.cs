namespace Superheroes
{
    public interface ICharactersProvider
    {
        Task<CharactersResponse> GetCharacters();
    }
}
