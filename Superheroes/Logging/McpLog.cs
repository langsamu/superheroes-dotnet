namespace Superheroes.Logging;

internal static partial class McpLog
{
    [LoggerMessage(EventId = 3001, Level = LogLevel.Debug, Message = "MCP tool request {Uri} succeeded")]
    public static partial void ToolRequestSucceeded(this ILogger logger, string uri);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Debug, Message = "MCP tool request {Uri} failed with {Status}: {Error}")]
    public static partial void ToolRequestFailed(this ILogger logger, string uri, int status, string error);
}
