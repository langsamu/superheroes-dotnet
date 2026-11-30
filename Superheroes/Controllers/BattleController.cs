namespace Superheroes.Controllers;

[ApiController]
[Route("battle")]
public class BattleController : ControllerBase
{
    [HttpGet]
    [HandleDataRetrievalErrors]
    [ApplyWeakness(Order = 0)]
    [CalculateWinner(Order = 2)]
    public void Get([FromQuery] Battle _) { }
}
