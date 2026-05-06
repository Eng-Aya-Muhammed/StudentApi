using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _repo;
    private readonly IStudentRepository _studentRepo;
    private readonly IClassRepository _classRepo;
    private readonly IMapper _mapper;

    public EnrollmentService(
        IEnrollmentRepository repo,
        IStudentRepository studentRepo,
        IClassRepository classRepo,
        IMapper mapper)
    {
        _repo = repo;
        _studentRepo = studentRepo;
        _classRepo = classRepo;
        _mapper = mapper;
    }

    public (EnrollmentResponse? Result, string? Error) Enroll(CreateEnrollmentRequest req)
    {
        if (_studentRepo.GetById(req.StudentId) is null)
            return (null, $"Student with id {req.StudentId} does not exist.");

        if (_classRepo.GetById(req.ClassId) is null)
            return (null, $"Class with id {req.ClassId} does not exist.");

        bool alreadyEnrolled = _repo.GetAll()
            .Any(e => e.StudentId == req.StudentId && e.ClassId == req.ClassId);

        if (alreadyEnrolled)
            return (null, $"Student {req.StudentId} is already enrolled in class {req.ClassId}.");

        var enrollment = new Enrollment
        {
            Id = _repo.NextId(),
            StudentId = req.StudentId,
            ClassId = req.ClassId,
            EnrollmentDate = DateTime.UtcNow
        };

        _repo.Add(enrollment);
        return (_mapper.Map<EnrollmentResponse>(enrollment), null);
    }
}