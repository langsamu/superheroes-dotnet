namespace Superheroes.Controllers;

[ApiController]
[Route("battle")]
public class BattleController : ControllerBase
{
    [HttpGet]
    [HandleDataRetrievalErrors]
    public ActionResult<CharacterResponse> Get([FromQuery] Battle battle)
    {
        var heroScore = battle.Hero.Score;
        if(battle.Hero.Weakness == battle.Villain.Name)
        {
            heroScore--;
        }

        if(heroScore > battle.Villain.Score)
        {
            return battle.Hero;
        }

        return battle.Villain;
    }
}
