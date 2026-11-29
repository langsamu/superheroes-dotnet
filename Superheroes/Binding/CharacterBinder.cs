namespace Superheroes.Binding;

internal class CharacterBinder(ICharactersProvider charactersProvider, ILogger<CharacterBinder> logger) : IModelBinder
{
    async Task IModelBinder.BindModelAsync(ModelBindingContext bindingContext)
    {
        var name = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;
        if (name is null)
        {
            logger.CharacterMissing(bindingContext.ModelName);
            return;
        }

        var characters = await charactersProvider.GetCharactersAsync(bindingContext.HttpContext.RequestAborted);
        var character = characters.Items.FirstOrDefault(c => c.Name == name);
        if (character is null)
        {
            logger.UnknownCharacter(bindingContext.ModelName, name);
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, $"Unknown character '{name}'.");
            bindingContext.Result = ModelBindingResult.Success(null);
            return;
        }

        logger.CharacterResolved(bindingContext.ModelName, character.Name, character.Type, character.Score);
        bindingContext.Result = ModelBindingResult.Success(character);
    }
}
