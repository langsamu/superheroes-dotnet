namespace Superheroes.Logging;

internal static partial class BattleLog
{
    [LoggerMessage(EventId = 1001, Level = LogLevel.Debug, Message = "No {Role} given")]
    public static partial void CharacterMissing(this ILogger logger, string role);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Debug, Message = "Unknown {Role} '{Name}'")]
    public static partial void UnknownCharacter(this ILogger logger, string role, string name);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Debug, Message = "Resolved {Role} '{Name}' as {Type} with score {Score}")]
    public static partial void CharacterResolved(this ILogger logger, string role, string name, CharacterType type, double score);

    [LoggerMessage(EventId = 1004, Level = LogLevel.Debug, Message = "{Hero} loses a point against {Villain}: {Score} to {WeakenedScore}")]
    public static partial void WeaknessApplied(this ILogger logger, string hero, string villain, double score, double weakenedScore);

    [LoggerMessage(EventId = 1005, Level = LogLevel.Debug, Message = "{Hero} has no weakness against {Villain}")]
    public static partial void NoWeakness(this ILogger logger, string hero, string villain);

    [LoggerMessage(EventId = 1006, Level = LogLevel.Debug, Message = "Tie between {Hero} and {Villain} at {Score}")]
    public static partial void Tie(this ILogger logger, string hero, string villain, double score);

    [LoggerMessage(EventId = 1007, Level = LogLevel.Debug, Message = "{Winner} wins: {Hero} {HeroScore} against {Villain} {VillainScore}")]
    public static partial void Winner(this ILogger logger, string winner, string hero, double heroScore, string villain, double villainScore);
}
