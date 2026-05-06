using StudentApi.Application.DTOs;

namespace StudentApi.Application.Interfaces;

public interface IClassService
{
    ClassResponse Create(CreateClassRequest req);
    PagedResult<ClassResponse> GetAll(int page, int pageSize, string? name, string? teacher);
    ClassResponse? GetById(int id);
    public (bool Success, string? Error) Delete(int id);
}