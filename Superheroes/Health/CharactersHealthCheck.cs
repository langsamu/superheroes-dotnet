namespace Superheroes.Health;

internal class CharactersHealthCheck(ICharactersProvider charactersProvider) : IHealthCheck
{
    async Task<HealthCheckResult> IHealthCheck.CheckHealthAsync(HealthCheckContext _, CancellationToken ct)
    {
        try
        {
            await charactersProvider.GetCharactersAsync(ct);

            return HealthCheckResult.Healthy();
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or TaskCanceledException { InnerException: TimeoutException })
        {
            return HealthCheckResult.Unhealthy("The character data is unavailable.", e);
        }
    }
}
