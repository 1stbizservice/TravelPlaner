using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UserManagement.DTOs.Internal;
public sealed class EnumerableException<T>(IEnumerable<T> Errors) : Exception {
    public readonly IEnumerable<T> Errors = Errors;
}
public sealed class InvalidPayloadException(ModelStateDictionary modelState) : Exception("Invalid payload")
{
    public ModelStateDictionary ModelState => modelState;
}