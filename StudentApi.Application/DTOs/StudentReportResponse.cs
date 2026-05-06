namespace StudentApi.Application.DTOs;

public record StudentReportResponse(
    int StudentId,
    string FullName,
    IEnumerable<ClassMarkEntry> Classes,
    decimal OverallAverage);