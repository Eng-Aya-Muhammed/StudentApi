namespace StudentApi.Application.DTOs;

public record MarkResponse(int Id, int StudentId, int ClassId, decimal ExamMark, decimal AssignmentMark, decimal TotalMark);