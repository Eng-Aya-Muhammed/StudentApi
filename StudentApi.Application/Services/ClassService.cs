using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository _repo;
    private readonly IMapper _mapper;

    public ClassService(IClassRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public ClassResponse Create(CreateClassRequest req)
    {
        var cls = _mapper.Map<SchoolClass>(req);
        cls.Id = _repo.NextId();
        _repo.Add(cls);
        return _mapper.Map<ClassResponse>(cls);
    }

    public PagedResult<ClassResponse> GetAll(int page, int pageSize, string? name, string? teacher)
    {
        var query = _repo.GetAll();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(c => c.Name.ToLower().Contains(name.ToLower()));

        if (!string.IsNullOrWhiteSpace(teacher))
            query = query.Where(c => c.Teacher.ToLower().Contains(teacher.ToLower()));

        var list = query.OrderBy(c => c.Id).ToList();
        var items = list
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => _mapper.Map<ClassResponse>(c));

        return new PagedResult<ClassResponse>(items, list.Count, page, pageSize);
    }

    public ClassResponse? GetById(int id)
    {
        var cls = _repo.GetById(id);
        return cls is null ? null : _mapper.Map<ClassResponse>(cls);
    }

    public (bool Success, string? Error) Delete(int id)
    {
        if (_repo.GetById(id) is null)
            return (false, $"Class with id {id} does not exist.");

        return (_repo.Delete(id), null);
    }
}