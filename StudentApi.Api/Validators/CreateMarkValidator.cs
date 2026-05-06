using FastEndpoints;
using FluentValidation;
using StudentApi.Application.DTOs;

namespace StudentApi.Api.Validators;

public class CreateMarkValidator : Validator<CreateMarkRequest>
{
    public CreateMarkValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("StudentId must be positive.");
        RuleFor(x => x.ClassId).GreaterThan(0).WithMessage("ClassId must be positive.");
        RuleFor(x => x.ExamMark).GreaterThanOrEqualTo(0).LessThanOrEqualTo(100);
        RuleFor(x => x.AssignmentMark).GreaterThanOrEqualTo(0).LessThanOrEqualTo(100);
    }
}