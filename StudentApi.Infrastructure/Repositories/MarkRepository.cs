using System.Collections.Concurrent;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Infrastructure.Repositories;

public class MarkRepository : IMarkRepository
{
    private readonly ConcurrentDictionary<int, Mark> _store = new();
    private int _counter;

    public void Add(Mark mark) => _store[mark.Id] = mark;
    public IEnumerable<Mark> GetAll() => _store.Values;
    public int NextId() => Interlocked.Increment(ref _counter);
}