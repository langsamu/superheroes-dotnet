using static Superheroes.Filters.RecordBattleMetricsAttribute;

namespace Superheroes.Filters;

internal class RecordBattleMetricsAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(BattleMetrics metrics) : IAlwaysRunResultFilter
    {
        void IResultFilter.OnResultExecuting(ResultExecutingContext _)
        {
        }

        void IResultFilter.OnResultExecuted(ResultExecutedContext context)
        {
            var status = context.HttpContext.Response.StatusCode;
            var winner = (context.Result as ObjectResult)?.Value as CharacterResponse;
            var outcome = status switch
            {
                StatusCodes.Status200OK => winner?.Type == CharacterType.Hero ? "hero_won" : "villain_won",
                StatusCodes.Status501NotImplemented => "tie",
                StatusCodes.Status400BadRequest => "rejected",
                StatusCodes.Status502BadGateway or StatusCodes.Status504GatewayTimeout => "failed",
                _ => "error"
            };

            var heroRejection = Rejection(nameof(Battle.Hero));
            var villainRejection = Rejection(nameof(Battle.Villain));

            var tags = new TagList
            {
                { "battle.outcome", outcome },
                { "battle.hero", Name(nameof(Battle.Hero), heroRejection) },
                { "battle.villain", Name(nameof(Battle.Villain), villainRejection) },
                { "battle.weakness_applied", context.HttpContext.Items.ContainsKey(BattleMetrics.WeaknessAppliedKey) },
                { "battle.channel", context.HttpContext.Request.Headers[BattleMetrics.ChannelHeader] == BattleMetrics.McpChannel ? BattleMetrics.McpChannel : "http" }
            };

            if (winner is not null)
            {
                tags.Add("battle.winner", winner.Name);
            }

            if (heroRejection is not null)
            {
                tags.Add("battle.hero_rejection", heroRejection);
            }

            if (villainRejection is not null)
            {
                tags.Add("battle.villain_rejection", villainRejection);
            }

            if (outcome is "failed")
            {
                tags.Add("error.type", status == StatusCodes.Status504GatewayTimeout ? "timeout" : "unavailable");
            }

            metrics.Record(tags);

            string Name(string key, string? rejection)
            {
                var known = outcome is not ("failed" or "error") && rejection is null or "wrong_type";
                return known && context.HttpContext.Request.Query[key] is [{ Length: > 0 } name] ? name : "unknown";
            }

            string? Rejection(string key)
            {
                if (!context.ModelState.TryGetValue(key, out var entry) || entry.Errors is not [var error, ..])
                {
                    return null;
                }

                return error.ErrorMessage switch
                {
                    var message when message.StartsWith("Unknown character", StringComparison.Ordinal) => "unknown",
                    var message when message.StartsWith("Must be a", StringComparison.Ordinal) => "wrong_type",
                    var message when message.StartsWith("A value for", StringComparison.Ordinal) => "missing",
                    _ => "invalid"
                };
            }
        }
    }
}
