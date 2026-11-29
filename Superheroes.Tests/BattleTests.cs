using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Threading.Tasks;
using Shouldly;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace Superheroes.Tests
{
    public class BattleTests
    {
        [Fact]
        public async Task CanGetHeros()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);

            var responseJson = await response.Content.ReadAsStringAsync();
            var responseObject = JsonConvert.DeserializeObject<JObject>(responseJson);

            responseObject.Value<string>("name").ShouldBe("Batman");
        }

        [Fact]
        public async Task DoesNotReuseCharactersFromPreviousBattle()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            var firstResponse = await client.GetAsync("battle?hero=Batman&villain=Joker");
            firstResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

            var secondResponse = await client.GetAsync("battle?hero=Superman&villain=Joker");
            var secondResponseJson = await secondResponse.Content.ReadAsStringAsync();

            secondResponseJson.ShouldNotContain("Batman");
        }

        [Fact]
        public async Task HeroLosesToVillainTheyAreWeakAgainst()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Weakness = "Joker",
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);

            var responseJson = await response.Content.ReadAsStringAsync();
            var responseObject = JsonConvert.DeserializeObject<JObject>(responseJson);

            responseObject.Value<string>("name").ShouldBe("Joker");
        }

        [Fact]
        public async Task WeaknessDoesNotBuildUpAcrossBattles()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Weakness = "Joker",
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8,
                        Type = "villain"
                    },
                    new CharacterResponse
                    {
                        Name = "Penguin",
                        Score = 7.5,
                        Type = "villain"
                    }
                }
            });

            var first = await client.GetAsync("battle?hero=Batman&villain=Joker");
            var firstObject = JsonConvert.DeserializeObject<JObject>(await first.Content.ReadAsStringAsync());
            firstObject.Value<string>("name").ShouldBe("Joker");

            var second = await client.GetAsync("battle?hero=Batman&villain=Penguin");
            var secondObject = JsonConvert.DeserializeObject<JObject>(await second.Content.ReadAsStringAsync());
            secondObject.Value<string>("name").ShouldBe("Batman");

            var third = await client.GetAsync("battle?hero=Batman&villain=Joker");
            var thirdObject = JsonConvert.DeserializeObject<JObject>(await third.Content.ReadAsStringAsync());
            thirdObject.Value<string>("name").ShouldBe("Joker");
        }

        [Theory]
        [InlineData("battle")]
        [InlineData("battle?hero=Batman")]
        [InlineData("battle?villain=Joker")]
        public async Task ReturnsBadRequestWhenHeroOrVillainIsMissing(string url)
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            var response = await client.GetAsync(url);

            response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("battle?hero=Nobody&villain=Joker")]
        [InlineData("battle?hero=Batman&villain=Nobody")]
        [InlineData("battle?hero=Nobody&villain=Nobody")]
        public async Task ReturnsNotFoundForUnknownCharacters(string url)
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            var response = await client.GetAsync(url);

            response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        [Theory]
        [InlineData("battle?hero=Joker&villain=Batman")]
        [InlineData("battle?hero=Batman&villain=Superman")]
        [InlineData("battle?hero=Joker&villain=Lex%20Luthor")]
        public async Task ReturnsBadRequestForWrongCharacterTypes(string url)
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Superman",
                        Score = 9.6,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    },
                    new CharacterResponse
                    {
                        Name = "Lex Luthor",
                        Score = 8,
                        Type = "villain"
                    }
                }
            });

            var response = await client.GetAsync(url);

            response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ReturnsBadGatewayWhenRequestFails()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            charactersProvider.FakeException(new HttpRequestException());

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");

            response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        }

        [Fact]
        public async Task ReturnsGatewayTimeoutWhenRequestTimesOut()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            charactersProvider.FakeException(new TaskCanceledException("timeout", new TimeoutException()));

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");

            response.StatusCode.ShouldBe(HttpStatusCode.GatewayTimeout);
        }

        [Fact]
        public async Task ReturnsBadGatewayWhenResponseIsMalformed()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    }
                }
            });

            charactersProvider.FakeException(new JsonReaderException());

            var response = await client.GetAsync("battle?hero=Batman&villain=Joker");

            response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        }

        [Fact]
        public async Task SupermanBeatsLexLuthor()
        {
            var charactersProvider = new FakeCharactersProvider();

            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICharactersProvider));
                        if (descriptor != null)
                        {
                            services.Remove(descriptor);
                        }
                        services.AddSingleton<ICharactersProvider>(charactersProvider);
                    });
                });

            var client = factory.CreateClient();

            charactersProvider.FakeResponse(new CharactersResponse
            {
                Items = new[]
                {
                    new CharacterResponse
                    {
                        Name = "Batman",
                        Score = 8.3,
                        Weakness = "Joker",
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Joker",
                        Score = 8.2,
                        Type = "villain"
                    },
                    new CharacterResponse
                    {
                        Name = "Superman",
                        Score = 9.6,
                        Weakness = "Lex Luthor",
                        Type = "hero"
                    },
                    new CharacterResponse
                    {
                        Name = "Lex Luthor",
                        Score = 8,
                        Type = "villain"
                    }
                }
            });

            var response = await client.GetAsync("battle?hero=Superman&villain=Lex%20Luthor");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);

            var responseJson = await response.Content.ReadAsStringAsync();
            var responseObject = JsonConvert.DeserializeObject<JObject>(responseJson);

            responseObject.Value<string>("name").ShouldBe("Superman");
        }
    }
}
