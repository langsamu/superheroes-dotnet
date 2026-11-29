using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Superheroes.Controllers
{
    [Route("battle")]
    public class BattleController : Controller
    {
        private readonly ICharactersProvider _charactersProvider;

        public BattleController(ICharactersProvider charactersProvider)
        {
            _charactersProvider = charactersProvider;
        }

        public async Task<IActionResult> Get(string hero, string villain)
        {
            if(string.IsNullOrWhiteSpace(hero) || string.IsNullOrWhiteSpace(villain))
            {
                return BadRequest();
            }

            var characters = await _charactersProvider.GetCharacters();

            CharacterResponse heroCharacter = null;
            CharacterResponse villainCharacter = null;

            foreach(var character in characters.Items)
            {
                if(character.Name == hero)
                {
                    heroCharacter = character;
                }
                if(character.Name == villain)
                {
                    villainCharacter = character;
                }
            }

            if(heroCharacter == null || villainCharacter == null)
            {
                return NotFound();
            }

            if(heroCharacter.Type != "hero" || villainCharacter.Type != "villain")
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
                return Ok(heroCharacter);
            }

            return Ok(villainCharacter);
        }
    }
}