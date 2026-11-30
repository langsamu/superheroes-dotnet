using static Superheroes.Filters.ApplyWeaknessAttribute;

namespace Superheroes.Filters;

internal class ApplyWeaknessAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILogger<ApplyWeaknessAttribute> logger) : IActionFilter
    {
        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            var battle = context.ActionArguments.Values.OfType<Battle>().Single();

            if (battle.Hero.Weakness != battle.Villain.Name)
            {
                logger.NoWeakness(battle.Hero.Name, battle.Villain.Name);
                return;
            }

            var weakened = battle.Hero with { Score = battle.Hero.Score - 1 };
            logger.WeaknessApplied(battle.Hero.Name, battle.Villain.Name, battle.Hero.Score, weakened.Score);

            battle.Hero = weakened;
            context.HttpContext.Items[BattleMetrics.WeaknessAppliedKey] = true;
        }

        void IActionFilter.OnActionExecuted(ActionExecutedContext _)
        {
        }
    }
}
