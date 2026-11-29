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

        if(battle.Hero.Type != CharacterType.Hero || battle.Villain.Type != CharacterType.Villain)
        {
            return BadRequest();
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
