#nullable disable
using FluentValidation;

namespace FluentWebApplication.Models;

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