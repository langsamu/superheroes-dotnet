namespace Superheroes.Tests;

internal class FakeCharactersProvider : ICharactersProvider
{
    CharactersResponse? response;
    Exception? exception;

    public void FakeResponse(CharactersResponse response)
    {
        this.response = response;
    }

    public void FakeException(Exception exception)
    {
        this.exception = exception;
    }

    Task<CharactersResponse> ICharactersProvider.GetCharactersAsync(CancellationToken _)
    {
        if (exception is not null)
        {
            return Task.FromException<CharactersResponse>(exception);
        }

        return Task.FromResult(response ?? throw new InvalidOperationException("Response was not faked."));
    }
}
