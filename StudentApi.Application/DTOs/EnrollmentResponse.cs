namespace StudentApi.Application.DTOs;

public record EnrollmentResponse(int Id, int StudentId, int ClassId, DateTime EnrollmentDate);