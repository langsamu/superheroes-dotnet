using static Superheroes.Filters.RejectTieAttribute;

namespace Superheroes.Filters;

internal class RejectTieAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILogger<RejectTieAttribute> logger) : IActionFilter
    {
        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            var battle = context.ActionArguments.Values.OfType<Battle>().Single();

            if (battle.Hero.Score != battle.Villain.Score)
            {
                return;
            }

            logger.Tie(battle.Hero.Name, battle.Villain.Name, battle.Hero.Score);

            context.Result = ((ControllerBase)context.Controller).Problem(
                detail: $"{battle.Hero.Name} and {battle.Villain.Name} have equal scores, and ties are not implemented.",
                statusCode: StatusCodes.Status501NotImplemented);
        }

        void IActionFilter.OnActionExecuted(ActionExecutedContext _)
        {
        }
    }
}
