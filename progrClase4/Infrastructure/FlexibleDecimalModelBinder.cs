using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace progrClase4.Infrastructure;

/// <summary>
/// Acepta montos escritos con punto o con coma decimal, sin depender
/// de la configuración regional del navegador. La aplicación muestra
/// los importes con la cultura local (es-BO) pero los formularios HTML
/// envían el valor con punto; este binder admite ambos formatos.
/// </summary>
public sealed class FlexibleDecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        var raw = valueResult.FirstValue;

        if (string.IsNullOrWhiteSpace(raw))
        {
            return Task.CompletedTask;
        }

        var normalized = raw.Trim();

        if (normalized.Contains(',') && normalized.Contains('.'))
        {
            // Formato 1.234,56: el punto agrupa miles y la coma es decimal.
            normalized = normalized.Replace(".", string.Empty).Replace(',', '.');
        }
        else if (normalized.Contains(','))
        {
            // Formato 1234,56.
            normalized = normalized.Replace(',', '.');
        }

        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(
                bindingContext.ModelName,
                "Ingrese un monto numérico válido (por ejemplo 250,50).");
        }

        return Task.CompletedTask;
    }
}

public sealed class FlexibleDecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var type = context.Metadata.ModelType;

        return type == typeof(decimal) || type == typeof(decimal?)
            ? new FlexibleDecimalModelBinder()
            : null;
    }
}
