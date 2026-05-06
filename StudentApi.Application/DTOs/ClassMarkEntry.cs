namespace StudentApi.Application.DTOs;

public record ClassMarkEntry(int ClassId, string ClassName, decimal ExamMark, decimal AssignmentMark, decimal TotalMark);