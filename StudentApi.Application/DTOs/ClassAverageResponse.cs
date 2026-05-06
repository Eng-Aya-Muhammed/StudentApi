namespace StudentApi.Application.DTOs;

public record ClassAverageResponse(int ClassId, string ClassName, double AverageTotalMark, int StudentCount);