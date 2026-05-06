namespace StudentApi.Application.DTOs;

public record CreateMarkRequest(int StudentId, int ClassId, decimal ExamMark, decimal AssignmentMark);