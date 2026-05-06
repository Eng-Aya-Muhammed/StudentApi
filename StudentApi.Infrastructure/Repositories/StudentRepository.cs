using System.Collections.Concurrent;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly ConcurrentDictionary<int, Student> _store = new();
    private int _counter;

    public void Add(Student student) => _store[student.Id] = student;
    public Student? GetById(int id) => _store.TryGetValue(id, out var s) ? s : null;
    public IEnumerable<Student> GetAll() => _store.Values;
    public bool Delete(int id) => _store.TryRemove(id, out _);
    public int NextId() => Interlocked.Increment(ref _counter);
}