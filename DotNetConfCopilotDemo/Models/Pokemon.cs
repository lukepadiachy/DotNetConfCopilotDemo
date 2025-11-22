namespace DotNetConfCopilotDemo.Models;

public class Pokemon
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Height { get; set; }
    public int Weight { get; set; }
    public Sprites? Sprites { get; set; }
    public List<PokemonType> Types { get; set; } = [];
    public List<PokemonAbility> Abilities { get; set; } = [];
}

public class Sprites
{
    public string? FrontDefault { get; set; }
    public OtherSprites? Other { get; set; }
}

public class OtherSprites
{
    public OfficialArtwork? OfficialArtwork { get; set; }
}

public class OfficialArtwork
{
    public string? FrontDefault { get; set; }
}

public class PokemonType
{
    public int Slot { get; set; }
    public TypeInfo Type { get; set; } = new();
}

public class TypeInfo
{
    public string Name { get; set; } = string.Empty;
}

public class PokemonAbility
{
    public bool IsHidden { get; set; }
    public int Slot { get; set; }
    public AbilityInfo Ability { get; set; } = new();
}

public class AbilityInfo
{
    public string Name { get; set; } = string.Empty;
}
