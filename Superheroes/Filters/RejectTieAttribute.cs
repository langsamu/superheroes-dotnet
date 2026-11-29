namespace Superheroes.Filters;

internal class RejectTieAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var battle = context.ActionArguments.Values.OfType<Battle>().Single();

        if (battle.Hero.Score != battle.Villain.Score)
        {
            return;
        }

        context.Result = ((ControllerBase)context.Controller).Problem(
            detail: $"{battle.Hero.Name} and {battle.Villain.Name} have equal scores, and ties are not implemented.",
            statusCode: StatusCodes.Status501NotImplemented);
    }
}
