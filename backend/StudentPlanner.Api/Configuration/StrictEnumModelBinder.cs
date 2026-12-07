using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudentPlanner.Api.Configuration;

/// <summary>
/// Enumi u adresi (query string, npr. ?status=inProgress) prihvaćaju se samo po IMENU vrijednosti,
/// bez razlike velikih i malih slova. Ugrađeni pretvarač pušta broj unutar enuma (?priority=1 → Medium)
/// i zarez kao zastavice (?status=todo,completed → Completed); ovdje je to 400 kao i svaki drugi
/// neispravan upit. Prazna vrijednost (?status=) znači "nije zadano". Tijelo zahtjeva (JSON) ovo ne
/// koristi.
/// </summary>
public sealed class StrictEnumModelBinder(Type enumType) : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (value == ValueProviderResult.None)
        {
            return Task.CompletedTask; // parametar nije poslan
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
        var text = value.FirstValue;
        if (string.IsNullOrEmpty(text))
        {
            return Task.CompletedTask; // prazno = nije zadano
        }

        // Imena u JSON-u ("inProgress") su imena članova enuma s malim početnim slovom.
        var name = Enum.GetNames(enumType).FirstOrDefault(n => string.Equals(n, text, StringComparison.OrdinalIgnoreCase));
        if (name is null)
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, $"The value '{text}' is not valid.");
            bindingContext.Result = ModelBindingResult.Failed();
            return Task.CompletedTask;
        }

        bindingContext.Result = ModelBindingResult.Success(Enum.Parse(enumType, name));
        return Task.CompletedTask;
    }
}

/// <summary>
/// Uključuje StrictEnumModelBinder za svaki enum (i nullable enum, i elemente popisa). U Program.cs
/// zamjenjuje ugrađeni EnumTypeModelBinderProvider NA NJEGOVOM MJESTU, pa [FromBody], [FromHeader]
/// i [ModelBinder] i dalje imaju prednost, kao i prije.
/// </summary>
public sealed class StrictEnumModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var type = Nullable.GetUnderlyingType(context.Metadata.ModelType) ?? context.Metadata.ModelType;
        return type.IsEnum ? new StrictEnumModelBinder(type) : null;
    }
}
