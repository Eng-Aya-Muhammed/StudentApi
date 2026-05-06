using StudentApi.Domain.Models;

namespace StudentApi.Application.Interfaces;

public interface IStudentRepository
{
    void Add(Student student);
    Student? GetById(int id);
    IEnumerable<Student> GetAll();
    bool Delete(int id);
    int NextId();
}