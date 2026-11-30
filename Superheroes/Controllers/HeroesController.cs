namespace Superheroes.Controllers;

[ApiController]
[Route("heroes")]
public class HeroesController : ControllerBase
{
    [HttpGet]
    [HandleDataRetrievalErrors]
    [ListHeroes]
    public void Get() { }
}
