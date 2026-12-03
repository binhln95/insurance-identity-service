using HotChocolate.Execution;
using Identity.Application.Common.Exceptions;

namespace Identity.Api.GraphQL.Errors;

/// <summary>Maps Application-layer exceptions to well-formed GraphQL errors.</summary>
public sealed class ApplicationErrorFilter : IErrorFilter
{
    public IError OnError(IError error) => error.Exception switch
    {
        ValidationException ex => ErrorBuilder.FromError(error)
            .SetMessage(ex.Message)
            .SetCode("VALIDATION_ERROR")
            .SetExtension("errors", ToSerializable(ex.Errors))
            .SetException(null)
            .Build(),

        _ => error,
    };

    // The GraphQL result serializer only understands primitives, lists and string-keyed dictionaries.
    private static List<object?> ToSerializable(IReadOnlyDictionary<string, string[]> errors) =>
        errors
            .Select(e => (object?)new Dictionary<string, object?>
            {
                ["property"] = e.Key,
                ["messages"] = e.Value.Cast<object?>().ToList(),
            })
            .ToList();
}
