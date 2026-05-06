using StudentApi.Domain.Models;

namespace StudentApi.Application.Interfaces;

public interface IEnrollmentRepository
{
    void Add(Enrollment enrollment);
    IEnumerable<Enrollment> GetAll();
    int NextId();
}