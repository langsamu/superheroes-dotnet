namespace Superheroes.Controllers;

[Route("heroes")]
public class HeroesController : Controller
{
    private readonly ICharactersProvider _charactersProvider;

    public HeroesController(ICharactersProvider charactersProvider)
    {
        _charactersProvider = charactersProvider;
    }

    public async Task<ActionResult<CharacterResponse[]>> GetAsync(CancellationToken ct)
    {
        CharactersResponse characters;
        try
        {
            characters = await _charactersProvider.GetCharactersAsync(ct);
        }
        catch(TaskCanceledException e) when (e.InnerException is TimeoutException)
        {
            return StatusCode(StatusCodes.Status504GatewayTimeout);
        }
        catch(HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway);
        }
        catch(JsonException)
        {
            return StatusCode(StatusCodes.Status502BadGateway);
        }

        return characters.Items.Where(character => character.Type == "hero").ToArray();
    }
}
