namespace Superheroes.Controllers;

[Route("battle")]
public class BattleController(ICharactersProvider charactersProvider) : Controller
{
    [HandleDataRetrievalErrors]
    public async Task<ActionResult<CharacterResponse>> GetAsync(Battle battle, CancellationToken ct)
    {
        if(!ModelState.IsValid)
        {
            return ValidationProblem();
        }

        var characters = await charactersProvider.GetCharactersAsync(ct);

        CharacterResponse? heroCharacter = null;
        CharacterResponse? villainCharacter = null;

        foreach(var character in characters.Items)
        {
            if(character.Name == battle.Hero)
            {
                heroCharacter = character;
            }
            if(character.Name == battle.Villain)
            {
                villainCharacter = character;
            }
        }

        if(heroCharacter == null || villainCharacter == null)
        {
            return NotFound();
        }

        if(heroCharacter.Type != CharacterType.Hero || villainCharacter.Type != CharacterType.Villain)
        {
            return BadRequest();
        }

        var heroScore = heroCharacter.Score;
        if(heroCharacter.Weakness == villainCharacter.Name)
        {
            heroScore--;
        }

        if(heroScore > villainCharacter.Score)
        {
            return heroCharacter;
        }

        return villainCharacter;
    }
}
