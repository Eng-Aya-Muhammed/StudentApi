using StudentApi.Domain.Models;

namespace StudentApi.Application.Interfaces;

public interface IMarkRepository
{
    void Add(Mark mark);
    IEnumerable<Mark> GetAll();
    int NextId();
}