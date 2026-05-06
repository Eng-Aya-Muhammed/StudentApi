using FastEndpoints;
using FluentValidation;
using StudentApi.Application.DTOs;

namespace StudentApi.Api.Validators;

public class CreateStudentValidator : Validator<CreateStudentRequest>
{
    public CreateStudentValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required.").MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required.").MaximumLength(100);
        RuleFor(x => x.Age).GreaterThan(0).WithMessage("Age must be positive.").LessThanOrEqualTo(120);
    }
}