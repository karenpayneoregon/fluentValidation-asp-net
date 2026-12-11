using FluentWebApplication.Models;
using Microsoft.Extensions.Options;

namespace FluentWebApplication.Classes;

/// <summary>
/// Provides validation logic for <see cref="FluentWebApplication.Models.MyOptions"/> configuration options.
/// </summary>
/// <remarks>
/// This class ensures that the <see cref="FluentWebApplication.Models.MyOptions"/> object adheres to specific
/// validation rules, such as required fields and value ranges.
/// </remarks>
public sealed class MyOptionsValidator : IValidateOptions<MyOptions>
{
    /// <summary>
    /// Validates the specified <see cref="FluentWebApplication.Models.MyOptions"/> instance.
    /// </summary>
    /// <param name="name">
    /// The name of the options instance being validated. This can be <c>null</c>.
    /// </param>
    /// <param name="options">
    /// The <see cref="FluentWebApplication.Models.MyOptions"/> instance to validate.
    /// </param>
    /// <returns>
    /// A <see cref="Microsoft.Extensions.Options.ValidateOptionsResult"/> indicating the result of the validation.
    /// Returns <see cref="Microsoft.Extensions.Options.ValidateOptionsResult.Success"/> if validation passes,
    /// or a failure result containing validation error messages if validation fails.
    /// </returns>
    /// <remarks>
    /// This method ensures that the <paramref name="options"/> object meets the following criteria:
    /// <list type="bullet">
    /// <item><description><c>ApplicationName</c> must not be null, empty, or whitespace.</description></item>
    /// <item><description><c>MaxRetryCount</c> must be between 1 and 10 (inclusive).</description></item>
    /// <item><description><c>TimeoutSeconds</c> must be between 5 and 120 (inclusive).</description></item>
    /// </list>
    /// </remarks>
    public ValidateOptionsResult Validate(string? name, MyOptions options)
    {
        List<string> failures = [];

        if (string.IsNullOrWhiteSpace(options.ApplicationName))
        {
            failures.Add("ApplicationName is required.");
        }

        if (options.MaxRetryCount is < 1 or > 10)
        {
            failures.Add("MaxRetryCount must be between 1 and 10.");
        }

        if (options.TimeoutSeconds is < 5 or > 120)
        {
            failures.Add("TimeoutSeconds must be between 5 and 120.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}