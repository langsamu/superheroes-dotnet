namespace Superheroes.Model;

/// <summary>Side of a character.</summary>
[Description("Side of a character.")]
[JsonConverter(typeof(JsonStringEnumConverter<CharacterType>))]
public enum CharacterType
{
    /// <summary>A hero.</summary>
    [JsonStringEnumMemberName("hero")]
    Hero,

    /// <summary>A villain.</summary>
    [JsonStringEnumMemberName("villain")]
    Villain
}
