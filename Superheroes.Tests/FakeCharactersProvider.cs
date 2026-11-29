namespace Superheroes.Tests
{
    internal class FakeCharactersProvider : ICharactersProvider
    {
        CharactersResponse response;
        Exception exception;

        public void FakeResponse(CharactersResponse response)
        {
            this.response = response;
        }

        public void FakeException(Exception exception)
        {
            this.exception = exception;
        }

        public Task<CharactersResponse> GetCharacters()
        {
            if (exception != null)
            {
                return Task.FromException<CharactersResponse>(exception);
            }

            return Task.FromResult(response);
        }
    }
}
