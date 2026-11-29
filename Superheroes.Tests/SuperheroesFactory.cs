using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Superheroes.Tests
{
    internal class SuperheroesFactory : WebApplicationFactory<Program>
    {
        private readonly ICharactersProvider _charactersProvider;

        public SuperheroesFactory(ICharactersProvider charactersProvider)
        {
            _charactersProvider = charactersProvider;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services => services.AddSingleton(_charactersProvider));
        }
    }
}
