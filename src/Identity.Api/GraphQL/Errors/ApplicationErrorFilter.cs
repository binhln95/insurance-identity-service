using HotChocolate.Execution;
using Identity.Application.Common.Exceptions;
using Identity.Domain.Common;

namespace Identity.Api.GraphQL.Errors;

/// <summary>Maps Application- and Domain-layer exceptions to well-formed GraphQL errors.</summary>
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

        AuthException ex => WithDetails(ErrorBuilder.FromError(error), ex.Details)
            .SetMessage(ex.Message)
            .SetCode(ex.Code)
            .SetException(null)
            .Build(),

        DomainException ex => ErrorBuilder.FromError(error)
            .SetMessage(ex.Message)
            .SetCode("DOMAIN_ERROR")
            .SetExtension("reason", ex.Code)
            .SetException(null)
            .Build(),

        _ => error,
    };

    private static ErrorBuilder WithDetails(ErrorBuilder builder, IReadOnlyDictionary<string, object?> details)
    {
        foreach (var (key, value) in details)
        {
            // Dates as ISO-8601 strings so every client parses them the same way.
            builder.SetExtension(key, value is DateTime date ? date.ToString("O") : value);
        }

        return builder;
    }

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
