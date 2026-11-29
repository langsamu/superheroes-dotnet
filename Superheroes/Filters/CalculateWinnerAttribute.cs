namespace Superheroes.Filters;

internal class CalculateWinnerAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var battle = context.ActionArguments.Values.OfType<Battle>().Single();

        var winner = battle.Hero.Score > battle.Villain.Score ? battle.Hero : battle.Villain;

        context.Result = new OkObjectResult(winner);
    }
}
