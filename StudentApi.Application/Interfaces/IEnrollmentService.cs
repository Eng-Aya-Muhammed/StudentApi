using StudentApi.Application.DTOs;

namespace StudentApi.Application.Interfaces;

public interface IEnrollmentService
{
    (EnrollmentResponse? Result, string? Error) Enroll(CreateEnrollmentRequest req);
}