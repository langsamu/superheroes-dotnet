namespace Superheroes.Metrics;

internal class BattleMetrics(IMeterFactory meterFactory)
{
    public const string MeterName = "Superheroes";

    public static readonly object WeaknessAppliedKey = new();

    public const string ChannelHeader = "Superheroes-Channel";

    public const string McpChannel = "mcp";

    private readonly Counter<long> battles = meterFactory.Create(MeterName).CreateCounter<long>("superheroes.battles", "{battle}", "Battles requested, by outcome and characters.");

    public void Record(in TagList tags)
    {
        battles.Add(1, tags);
    }
}
