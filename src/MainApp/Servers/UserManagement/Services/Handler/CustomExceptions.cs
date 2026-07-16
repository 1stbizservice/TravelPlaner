using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UserManagement.Services.Handler;
public sealed class EnumerableException<T>(IEnumerable<T> Errors) : Exception {
    public readonly IEnumerable<T> Errors = Errors;

}
public sealed class InvalidPayloadException(ModelStateDictionary modelState) : Exception
{
    public ModelStateDictionary ModelState => modelState;
}
