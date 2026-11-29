namespace Superheroes.Controllers;

[ApiController]
[Route("heroes")]
public class HeroesController(ICharactersProvider charactersProvider) : ControllerBase
{
    [HttpGet]
    [HandleDataRetrievalErrors]
    public async Task<ActionResult<CharacterResponse[]>> GetAsync(CancellationToken ct)
    {
        var characters = await charactersProvider.GetCharactersAsync(ct);

        return characters.Items.Where(character => character.Type == CharacterType.Hero).ToArray();
    }
}
