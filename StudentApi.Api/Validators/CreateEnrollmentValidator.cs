using FastEndpoints;
using FluentValidation;
using StudentApi.Application.DTOs;

namespace StudentApi.Api.Validators;

public class CreateEnrollmentValidator : Validator<CreateEnrollmentRequest>
{
    public CreateEnrollmentValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("StudentId must be positive.");
        RuleFor(x => x.ClassId).GreaterThan(0).WithMessage("ClassId must be positive.");
    }
}