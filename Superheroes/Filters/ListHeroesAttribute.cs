using static Superheroes.Filters.ListHeroesAttribute;

namespace Superheroes.Filters;

internal class ListHeroesAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ICharactersProvider charactersProvider, ILogger<ListHeroesAttribute> logger) : IAsyncActionFilter
    {
        async Task IAsyncActionFilter.OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate _)
        {
            var characters = await charactersProvider.GetCharactersAsync(context.HttpContext.RequestAborted);

            var heroes = characters.Items.Where(c => c.Type == CharacterType.Hero).ToList();
            logger.HeroesListed(heroes.Count);

            context.Result = new OkObjectResult(heroes);
        }
    }
}
