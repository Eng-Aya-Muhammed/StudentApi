using FastEndpoints;
using FluentValidation;
using StudentApi.Application.DTOs;

namespace StudentApi.Api.Validators;

public class CreateClassValidator : Validator<CreateClassRequest>
{
    public CreateClassValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Class name is required.").MaximumLength(200);
        RuleFor(x => x.Teacher).NotEmpty().WithMessage("Teacher is required.").MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.").MaximumLength(1000);
    }
}