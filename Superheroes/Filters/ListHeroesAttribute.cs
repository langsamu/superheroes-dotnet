using static Superheroes.Filters.ListHeroesAttribute;

namespace Superheroes.Filters;

internal class ListHeroesAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ICharactersProvider charactersProvider) : IAsyncActionFilter
    {
        async Task IAsyncActionFilter.OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate _)
        {
            var characters = await charactersProvider.GetCharactersAsync(context.HttpContext.RequestAborted);

            context.Result = new OkObjectResult(characters.Items.Where(c => c.Type == CharacterType.Hero).ToArray());
        }
    }
}
