namespace Superheroes.Model;

[Description("Side of a character.")]
[JsonConverter(typeof(JsonStringEnumConverter<CharacterType>))]
public enum CharacterType
{
    [JsonStringEnumMemberName("hero")]
    Hero,

    [JsonStringEnumMemberName("villain")]
    Villain
}
