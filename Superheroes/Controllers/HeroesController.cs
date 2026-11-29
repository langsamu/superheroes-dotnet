namespace Superheroes.Controllers;

[ApiController]
[Route("heroes")]
public class HeroesController : ControllerBase
{
    /// <summary>List heroes.</summary>
    /// <remarks>Returns all characters of type hero.</remarks>
    /// <response code="200">The heroes.</response>
    /// <response code="502">The character data is unavailable or invalid, as problem details ([RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)).</response>
    /// <response code="504">The character data timed out, as problem details ([RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)).</response>
    [HttpGet(Name = "GetHeroes")]
    [ProducesResponseType<IEnumerable<CharacterResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout, "application/problem+json")]
    [HandleDataRetrievalErrors]
    [ListHeroes]
    public void Get() { }
}
