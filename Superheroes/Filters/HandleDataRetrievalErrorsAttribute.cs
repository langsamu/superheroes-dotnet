using static Superheroes.Filters.HandleDataRetrievalErrorsAttribute;

namespace Superheroes.Filters;

internal class HandleDataRetrievalErrorsAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILogger<HandleDataRetrievalErrorsAttribute> logger) : IExceptionFilter
    {
        void IExceptionFilter.OnException(ExceptionContext context)
        {
            switch (context.Exception)
            {
                case TaskCanceledException { InnerException: TimeoutException }:
                    logger.CharactersTimedOut(context.Exception);
                    context.Result = new StatusCodeResult(StatusCodes.Status504GatewayTimeout);
                    break;
                case HttpRequestException or JsonException:
                    logger.CharactersUnavailable(context.Exception);
                    context.Result = new StatusCodeResult(StatusCodes.Status502BadGateway);
                    break;
                default:
                    return;
            }

            context.ExceptionHandled = true;
        }
    }
}
