using Distags.Contracts;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Distags.Api.Binding;

/// <summary>
/// Binds a <see cref="LevelIdentifierDto"/> from the <c>{levelType}/{levelKey}</c> route values.
/// </summary>
public class LevelIdentifierModelBinder : IModelBinder
{
    public const string RouteTemplate = "{" + LevelTypeRouteValue + "}/{" + LevelKeyRouteValue + "}";

    private const string LevelTypeRouteValue = "levelType";
    private const string LevelKeyRouteValue = "levelKey";

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        string? levelType = bindingContext.ValueProvider.GetValue(LevelTypeRouteValue).FirstValue;
        string? levelKey = bindingContext.ValueProvider.GetValue(LevelKeyRouteValue).FirstValue;

        if (LevelIdentifierDto.TryParse(levelType, levelKey, out LevelIdentifierDto? levelIdentifier))
        {
            bindingContext.Result = ModelBindingResult.Success(levelIdentifier);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(
                bindingContext.ModelName,
                $"'{levelType}/{levelKey}' is not a valid level identifier.");
            bindingContext.Result = ModelBindingResult.Failed();
        }

        return Task.CompletedTask;
    }
}
