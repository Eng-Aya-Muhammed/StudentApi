using StudentApi.Application.DTOs;

namespace StudentApi.Application.Interfaces;

public interface IReportService
{
    (object? Result, string? Error) GetStudentReport(int? studentId);
}