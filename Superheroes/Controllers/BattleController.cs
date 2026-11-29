namespace Superheroes.Controllers;

[ApiController]
[Route("battle")]
public class BattleController : ControllerBase
{
    [HttpGet]
    [HandleDataRetrievalErrors]
    [ApplyWeakness(Order = 0)]
    public ActionResult<CharacterResponse> Get([FromQuery] Battle battle)
    {
        if(battle.Hero.Score > battle.Villain.Score)
        {
            return battle.Hero;
        }

        return battle.Villain;
    }
}
