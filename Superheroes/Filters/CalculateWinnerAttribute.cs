using static Superheroes.Filters.CalculateWinnerAttribute;

namespace Superheroes.Filters;

internal class CalculateWinnerAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILogger<CalculateWinnerAttribute> logger) : IActionFilter
    {
        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            var battle = context.ActionArguments.Values.OfType<Battle>().Single();

            var winner = battle.Hero.Score > battle.Villain.Score ? battle.Hero : battle.Villain;
            logger.Winner(winner.Name, battle.Hero.Name, battle.Hero.Score, battle.Villain.Name, battle.Villain.Score);

            context.Result = new OkObjectResult(winner);
        }

        void IActionFilter.OnActionExecuted(ActionExecutedContext _)
        {
        }
    }
}
