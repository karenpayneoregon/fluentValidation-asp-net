#nullable disable
using FluentValidation;
using FluentWebApplication.Models;

namespace FluentWebApplication.Validators;

/// <summary>
/// Provides validation rules for the <see cref="Models.Person"/> model.
/// </summary>
/// <remarks>
/// This class defines validation logic for properties of the <see cref="Models.Person"/> model,
/// ensuring that required fields are not empty and that the email address is in a valid format.
/// </remarks>
public class PersonValidator : AbstractValidator<Person>
{
    
    public PersonValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty()
            .WithMessage("{PropertyName} must not be empty.");
        RuleFor(x => x.LastName).NotEmpty()
            .WithMessage("{PropertyName} must not be empty.");
        RuleFor(x => x.EmailAddress).NotEmpty()
            .WithMessage("{PropertyName} must not be empty.")
            .EmailAddress();
    }
}