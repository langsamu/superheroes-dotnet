using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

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

            CharactersResponse characters;
            try
            {
                characters = await _charactersProvider.GetCharacters();
            }
            catch(TaskCanceledException e) when (e.InnerException is TimeoutException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch(HttpRequestException)
            {
                return StatusCode(StatusCodes.Status502BadGateway);
            }
            catch(JsonException)
            {
                return StatusCode(StatusCodes.Status502BadGateway);
            }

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
