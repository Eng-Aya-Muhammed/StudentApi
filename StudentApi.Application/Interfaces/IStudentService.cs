using StudentApi.Application.DTOs;

namespace StudentApi.Application.Interfaces;

public interface IStudentService
{
    StudentResponse Create(CreateStudentRequest req);
    PagedResult<StudentResponse> GetAll(int page, int pageSize, string? name, int? age);
    StudentResponse? GetById(int id);
    (StudentResponse? Result, string? Error) Update(int id, UpdateStudentRequest req);
    public (bool Success, string? Error) Delete(int id);
}