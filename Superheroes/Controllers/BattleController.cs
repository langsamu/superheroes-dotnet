namespace Superheroes.Controllers;

[ApiController]
[Route("battle")]
public class BattleController : ControllerBase
{
    [HttpGet(Name = "GetBattle")]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status501NotImplemented, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout, "application/problem+json")]
    [HandleDataRetrievalErrors]
    [ApplyWeakness(Order = 0)]
    [RejectTie(Order = 1)]
    [CalculateWinner(Order = 2)]
    public void Get([FromQuery] Battle _) { }
}
