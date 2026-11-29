namespace Superheroes.Controllers;

[ApiController]
[Route("battle")]
public class BattleController : ControllerBase
{
    /// <summary>Battle a hero against a villain.</summary>
    /// <remarks>Returns the winner. A hero loses one point when the villain is its weakness.</remarks>
    /// <response code="200">The winner.</response>
    /// <response code="400">The hero or the villain is missing, unknown or of the wrong type, as validation problem details ([RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)).</response>
    /// <response code="501">The hero and the villain have equal scores, which is not implemented yet, as problem details ([RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)).</response>
    /// <response code="502">The character data is unavailable or invalid, as problem details ([RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)).</response>
    /// <response code="504">The character data timed out, as problem details ([RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)).</response>
    [HttpGet(Name = "GetBattle")]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status501NotImplemented, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout, "application/problem+json")]
    [HandleDataRetrievalErrors]
    [RecordBattleMetrics]
    [ApplyWeakness(Order = 0)]
    [RejectTie(Order = 1)]
    [CalculateWinner(Order = 2)]
    public void Get([FromQuery] Battle _) { }
}
