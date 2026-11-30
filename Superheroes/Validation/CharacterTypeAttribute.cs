namespace Superheroes.Validation;

[AttributeUsage(AttributeTargets.Property)]
internal class CharacterTypeAttribute(CharacterType type) : ValidationAttribute($"Must be a {type}")
{
    public override bool IsValid(object? value)
    {
        return value switch
        {
            null => true,
            CharacterResponse character => character.Type == type,
            _ => throw new InvalidCastException($"{nameof(CharacterTypeAttribute)} can only validate {nameof(CharacterResponse)}, not {value.GetType()}.")
        };
    }
}
