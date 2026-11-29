namespace Superheroes.Controllers;

[Route("battle")]
public class BattleController : Controller
{
    [HandleDataRetrievalErrors]
    public ActionResult<CharacterResponse> Get(Battle battle)
    {
        if(!ModelState.IsValid)
        {
            return ValidationProblem();
        }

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
