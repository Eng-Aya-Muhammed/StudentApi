using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    private readonly IMapper _mapper;

    public StudentService(IStudentRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public StudentResponse Create(CreateStudentRequest req)
    {
        var student = _mapper.Map<Student>(req);
        student.Id = _repo.NextId();
        _repo.Add(student);
        return _mapper.Map<StudentResponse>(student);
    }

    public PagedResult<StudentResponse> GetAll(int page, int pageSize, string? name, int? age)
    {
        var query = _repo.GetAll();

        if (!string.IsNullOrWhiteSpace(name))
        {
            var lower = name.ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(lower) ||
                s.LastName.ToLower().Contains(lower));
        }

        if (age.HasValue)
            query = query.Where(s => s.Age == age.Value);

        var list = query.OrderBy(s => s.Id).ToList();
        var items = list
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => _mapper.Map<StudentResponse>(s));

        return new PagedResult<StudentResponse>(items, list.Count, page, pageSize);
    }

    public StudentResponse? GetById(int id)
    {
        var student = _repo.GetById(id);
        return student is null ? null : _mapper.Map<StudentResponse>(student);
    }

    public (StudentResponse? Result, string? Error) Update(int id, UpdateStudentRequest req)
    {
        var student = _repo.GetById(id);
        if (student is null)
            return (null, $"Student with id {id} does not exist.");

        _mapper.Map(req, student);
        return (_mapper.Map<StudentResponse>(student), null);
    }

    public (bool Success, string? Error) Delete(int id)
    {
        if (_repo.GetById(id) is null)
            return (false, $"Student with id {id} does not exist.");

        return (_repo.Delete(id), null);
    }
}