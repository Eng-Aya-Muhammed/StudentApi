using System.Collections.Concurrent;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Infrastructure.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly ConcurrentDictionary<int, Enrollment> _store = new();
    private int _counter;

    public void Add(Enrollment enrollment) => _store[enrollment.Id] = enrollment;
    public IEnumerable<Enrollment> GetAll() => _store.Values;
    public int NextId() => Interlocked.Increment(ref _counter);
}