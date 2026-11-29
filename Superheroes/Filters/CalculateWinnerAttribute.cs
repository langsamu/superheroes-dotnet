using static Superheroes.Filters.CalculateWinnerAttribute;

namespace Superheroes.Filters;

internal class CalculateWinnerAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter : IActionFilter
    {
        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            var battle = context.ActionArguments.Values.OfType<Battle>().Single();

            var winner = battle.Hero.Score > battle.Villain.Score ? battle.Hero : battle.Villain;

            context.Result = new OkObjectResult(winner);
        }

        void IActionFilter.OnActionExecuted(ActionExecutedContext _)
        {
        }
    }
}
