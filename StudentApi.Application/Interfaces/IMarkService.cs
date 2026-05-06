using StudentApi.Application.DTOs;

namespace StudentApi.Application.Interfaces;

public interface IMarkService
{
    (MarkResponse? Result, string? Error) RecordMark(CreateMarkRequest req);
    (ClassAverageResponse? Result, string? Error) GetClassAverage(int classId);
}