using StudentApi.Domain.Models;

namespace StudentApi.Application.Interfaces;

public interface IClassRepository
{
    void Add(SchoolClass cls);
    SchoolClass? GetById(int id);
    IEnumerable<SchoolClass> GetAll();
    bool Delete(int id);
    int NextId();
}