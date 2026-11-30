namespace Superheroes.Logging;

internal static partial class CharactersLog
{
    [LoggerMessage(EventId = 2001, Level = LogLevel.Debug, Message = "Fetching characters from {Uri}")]
    public static partial void FetchingCharacters(this ILogger logger, string uri);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Debug, Message = "Fetched {Count} characters")]
    public static partial void CharactersFetched(this ILogger logger, int count);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Warning, Message = "The character data is unavailable or invalid")]
    public static partial void CharactersUnavailable(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Warning, Message = "The character data timed out")]
    public static partial void CharactersTimedOut(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 2005, Level = LogLevel.Debug, Message = "Not ready: the character data is unavailable")]
    public static partial void NotReady(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 2006, Level = LogLevel.Debug, Message = "Listing {Count} heroes")]
    public static partial void HeroesListed(this ILogger logger, int count);
}
