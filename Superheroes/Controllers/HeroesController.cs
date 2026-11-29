using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Superheroes.Controllers
{
    [Route("heroes")]
    public class HeroesController : Controller
    {
        private readonly ICharactersProvider _charactersProvider;

        public HeroesController(ICharactersProvider charactersProvider)
        {
            _charactersProvider = charactersProvider;
        }

        public async Task<IActionResult> Get()
        {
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

            return Ok(characters.Items.Where(character => character.Type == "hero").ToArray());
        }
    }
}
