using System.Collections.Concurrent;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly ConcurrentDictionary<int, SchoolClass> _store = new();
    private int _counter;

    public void Add(SchoolClass cls) => _store[cls.Id] = cls;
    public SchoolClass? GetById(int id) => _store.TryGetValue(id, out var c) ? c : null;
    public IEnumerable<SchoolClass> GetAll() => _store.Values;
    public bool Delete(int id) => _store.TryRemove(id, out _);
    public int NextId() => Interlocked.Increment(ref _counter);
    }