using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Tp.Contracts;

public sealed class UtcDateTimeModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var raw = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;
        if (string.IsNullOrWhiteSpace(raw)) return Task.CompletedTask;
        if (DateTime.TryParse(raw, CultureInfo.InvariantCulture,  DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var value))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
        } else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, $"'{raw}' is not a valid date (yyyy-MM-dd)");
        }
        return Task.CompletedTask;
    }
}

public sealed class UtcDateTimeModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
       return context.Metadata.UnderlyingOrModelType == typeof(DateTime) ?  new UtcDateTimeModelBinder() : null;
    }
}