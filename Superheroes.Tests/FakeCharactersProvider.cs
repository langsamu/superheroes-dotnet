using System;
using System.Threading.Tasks;

namespace Superheroes.Tests
{
    public class FakeCharactersProvider : ICharactersProvider
    {
        CharactersResponse _response;
        Exception _exception;
        
        public void FakeResponse(CharactersResponse response)
        {
            _response = response;
        }

        public void FakeException(Exception exception)
        {
            _exception = exception;
        }

        public Task<CharactersResponse> GetCharacters()
        {
            if (_exception != null)
            {
                return Task.FromException<CharactersResponse>(_exception);
            }

            return Task.FromResult(_response);
        }
    }
}
