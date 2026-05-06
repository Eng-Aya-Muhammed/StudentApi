using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Services;

public class MarkService : IMarkService
{
    private readonly IMarkRepository _repo;
    private readonly IStudentRepository _studentRepo;
    private readonly IClassRepository _classRepo;
    private readonly IEnrollmentRepository _enrollmentRepo;
    private readonly IMapper _mapper;

    public MarkService(
        IMarkRepository repo,
        IStudentRepository studentRepo,
        IClassRepository classRepo,
        IEnrollmentRepository enrollmentRepo,
        IMapper mapper)
    {
        _repo = repo;
        _studentRepo = studentRepo;
        _classRepo = classRepo;
        _enrollmentRepo = enrollmentRepo;
        _mapper = mapper;
    }

    public (MarkResponse? Result, string? Error) RecordMark(CreateMarkRequest req)
    {
        if (_studentRepo.GetById(req.StudentId) is null)
            return (null, $"Student with id {req.StudentId} does not exist.");

        if (_classRepo.GetById(req.ClassId) is null)
            return (null, $"Class with id {req.ClassId} does not exist.");

        bool enrolled = _enrollmentRepo.GetAll()
            .Any(e => e.StudentId == req.StudentId && e.ClassId == req.ClassId);

        if (!enrolled)
            return (null, $"Student {req.StudentId} is not enrolled in class {req.ClassId}.");

        var mark = new Mark
        {
            Id = _repo.NextId(),
            StudentId = req.StudentId,
            ClassId = req.ClassId,
            ExamMark = req.ExamMark,
            AssignmentMark = req.AssignmentMark
        };

        _repo.Add(mark);
        return (_mapper.Map<MarkResponse>(mark), null);
    }

    public (ClassAverageResponse? Result, string? Error) GetClassAverage(int classId)
    {
        var cls = _classRepo.GetById(classId);
        if (cls is null)
            return (null, $"Class with id {classId} does not exist.");

        var marks = _repo.GetAll().Where(m => m.ClassId == classId).ToList();

        if (marks.Count == 0)
            return (null, $"No marks recorded for class {classId} yet.");

        var avg = Math.Round(marks.Average(m => (double)m.TotalMark), 2);
        return (new ClassAverageResponse(classId, cls.Name, avg, marks.Count), null);
    }
}