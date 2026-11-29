namespace Superheroes.Filters;

internal class ApplyWeaknessAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var battle = context.ActionArguments.Values.OfType<Battle>().Single();

        if (battle.Hero.Weakness != battle.Villain.Name)
        {
            return;
        }

        battle.Hero = battle.Hero with { Score = battle.Hero.Score - 1 };
        context.HttpContext.Items[BattleMetrics.WeaknessAppliedKey] = true;
    }
}
