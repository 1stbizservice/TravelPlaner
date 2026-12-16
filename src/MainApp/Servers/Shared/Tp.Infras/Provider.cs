using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using Tp.Contracts;

namespace Tp.Infras.Provider;

public sealed class InProcessEventPublisher(IServiceProvider sp) : IIntegrationEventPublisher
{
    public async Task PublishAsync<T>(T evt, CancellationToken ct) where T : IIntegrationEvent
    {
        foreach(var handler in sp.GetServices<IIntegrationEventHandler<T>>())
        {
            await handler.HandleAsync(evt,ct);
        }
    }
}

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