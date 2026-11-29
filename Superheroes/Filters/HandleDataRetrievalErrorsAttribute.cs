using static Superheroes.Filters.HandleDataRetrievalErrorsAttribute;

namespace Superheroes.Filters;

internal class HandleDataRetrievalErrorsAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter : IExceptionFilter
    {
        void IExceptionFilter.OnException(ExceptionContext context)
        {
            context.Result = context.Exception switch
            {
                TaskCanceledException { InnerException: TimeoutException } => new StatusCodeResult(StatusCodes.Status504GatewayTimeout),
                HttpRequestException or JsonException => new StatusCodeResult(StatusCodes.Status502BadGateway),
                _ => null
            };
            context.ExceptionHandled = context.Result is not null;
        }
    }
}
