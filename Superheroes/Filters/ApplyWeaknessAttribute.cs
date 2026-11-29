using static Superheroes.Filters.ApplyWeaknessAttribute;

namespace Superheroes.Filters;

internal class ApplyWeaknessAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter : IActionFilter
    {
        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            var battle = context.ActionArguments.Values.OfType<Battle>().Single();

            if (battle.Hero.Weakness != battle.Villain.Name)
            {
                return;
            }

            battle.Hero = battle.Hero with { Score = battle.Hero.Score - 1 };
            context.HttpContext.Items[BattleMetrics.WeaknessAppliedKey] = true;
        }

        void IActionFilter.OnActionExecuted(ActionExecutedContext _)
        {
        }
    }
}
