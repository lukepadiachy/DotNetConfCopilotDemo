using System.Text.Json;
using DotNetConfCopilotDemo.Models;

namespace DotNetConfCopilotDemo.Services;

public class PokemonService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public PokemonService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };
    }

    public async Task<List<Pokemon>> GetPokemonListAsync(int limit = 20, int offset = 0)
    {
        try
        {
            var response = await _httpClient.GetAsync($"pokemon?limit={limit}&offset={offset}");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            var pokemonListResponse = JsonSerializer.Deserialize<PokemonListResponse>(content, _jsonOptions);
            
            var pokemonList = new List<Pokemon>();
            
            if (pokemonListResponse?.Results != null)
            {
                // Limit concurrent requests to avoid overwhelming the API
                var semaphore = new SemaphoreSlim(5);
                var tasks = pokemonListResponse.Results.Select(async p =>
                {
                    await semaphore.WaitAsync();
                    try
                    {
                        return await GetPokemonByNameAsync(p.Name);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });
                var results = await Task.WhenAll(tasks);
                pokemonList.AddRange(results.Where(p => p != null).Cast<Pokemon>());
            }
            
            return pokemonList;
        }
        catch
        {
            // Fallback to mock data if API is unavailable
            return GetMockPokemonList(limit);
        }
    }

    private List<Pokemon> GetMockPokemonList(int limit)
    {
        var mockData = new List<Pokemon>
        {
            new Pokemon
            {
                Id = 1,
                Name = "bulbasaur",
                Height = 7,
                Weight = 69,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/1.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/1.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "grass" } },
                    new PokemonType { Slot = 2, Type = new TypeInfo { Name = "poison" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "overgrow" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "chlorophyll" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 4,
                Name = "charmander",
                Height = 6,
                Weight = 85,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/4.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/4.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "fire" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "blaze" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "solar-power" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 7,
                Name = "squirtle",
                Height = 5,
                Weight = 90,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/7.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/7.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "water" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "torrent" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "rain-dish" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 25,
                Name = "pikachu",
                Height = 4,
                Weight = 60,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/25.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/25.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "electric" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "static" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "lightning-rod" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 6,
                Name = "charizard",
                Height = 17,
                Weight = 905,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/6.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/6.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "fire" } },
                    new PokemonType { Slot = 2, Type = new TypeInfo { Name = "flying" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "blaze" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "solar-power" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 9,
                Name = "blastoise",
                Height = 16,
                Weight = 855,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/9.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/9.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "water" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "torrent" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "rain-dish" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 94,
                Name = "gengar",
                Height = 15,
                Weight = 405,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/94.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/94.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "ghost" } },
                    new PokemonType { Slot = 2, Type = new TypeInfo { Name = "poison" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "cursed-body" } }
                }
            },
            new Pokemon
            {
                Id = 131,
                Name = "lapras",
                Height = 25,
                Weight = 2200,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/131.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/131.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "water" } },
                    new PokemonType { Slot = 2, Type = new TypeInfo { Name = "ice" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "water-absorb" } },
                    new PokemonAbility { Slot = 2, Ability = new AbilityInfo { Name = "shell-armor" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "hydration" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 143,
                Name = "snorlax",
                Height = 21,
                Weight = 4600,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/143.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/143.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "normal" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "immunity" } },
                    new PokemonAbility { Slot = 2, Ability = new AbilityInfo { Name = "thick-fat" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "gluttony" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 149,
                Name = "dragonite",
                Height = 22,
                Weight = 2100,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/149.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/149.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "dragon" } },
                    new PokemonType { Slot = 2, Type = new TypeInfo { Name = "flying" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "inner-focus" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "multiscale" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 150,
                Name = "mewtwo",
                Height = 20,
                Weight = 1220,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/150.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/150.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "psychic" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "pressure" } },
                    new PokemonAbility { Slot = 3, Ability = new AbilityInfo { Name = "unnerve" }, IsHidden = true }
                }
            },
            new Pokemon
            {
                Id = 151,
                Name = "mew",
                Height = 4,
                Weight = 40,
                Sprites = new Sprites
                {
                    FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/151.png",
                    Other = new OtherSprites
                    {
                        OfficialArtwork = new OfficialArtwork
                        {
                            FrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/151.png"
                        }
                    }
                },
                Types = new List<PokemonType>
                {
                    new PokemonType { Slot = 1, Type = new TypeInfo { Name = "psychic" } }
                },
                Abilities = new List<PokemonAbility>
                {
                    new PokemonAbility { Slot = 1, Ability = new AbilityInfo { Name = "synchronize" } }
                }
            }
        };

        return mockData.Take(Math.Min(limit, mockData.Count)).ToList();
    }

    public async Task<Pokemon?> GetPokemonByNameAsync(string name)
    {
        try
        {
            var response = await _httpClient.GetAsync($"pokemon/{name.ToLower()}");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            var pokemon = JsonSerializer.Deserialize<Pokemon>(content, _jsonOptions);
            
            return pokemon;
        }
        catch
        {
            return null;
        }
    }

    public async Task<Pokemon?> GetPokemonByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"pokemon/{id}");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            var pokemon = JsonSerializer.Deserialize<Pokemon>(content, _jsonOptions);
            
            return pokemon;
        }
        catch
        {
            return null;
        }
    }
}

public class PokemonListResponse
{
    public List<PokemonListItem> Results { get; set; } = [];
}

public class PokemonListItem
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
