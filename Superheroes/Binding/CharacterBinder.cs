namespace Superheroes.Binding;

internal class CharacterBinder(ICharactersProvider charactersProvider) : IModelBinder
{
    async Task IModelBinder.BindModelAsync(ModelBindingContext bindingContext)
    {
        var name = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;
        if (name is null)
        {
            return;
        }

        var characters = await charactersProvider.GetCharactersAsync(bindingContext.HttpContext.RequestAborted);
        var character = characters.Items.FirstOrDefault(c => c.Name == name);
        if (character is null)
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, $"Unknown character '{name}'.");
            bindingContext.Result = ModelBindingResult.Success(null);
            return;
        }

        bindingContext.Result = ModelBindingResult.Success(character);
    }
}
