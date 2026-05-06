using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Services;

public class ReportService : IReportService
{
    private readonly IStudentRepository _studentRepo;
    private readonly IClassRepository _classRepo;
    private readonly IEnrollmentRepository _enrollmentRepo;
    private readonly IMarkRepository _markRepo;

    public ReportService(
        IStudentRepository studentRepo,
        IClassRepository classRepo,
        IEnrollmentRepository enrollmentRepo,
        IMarkRepository markRepo)
    {
        _studentRepo = studentRepo;
        _classRepo = classRepo;
        _enrollmentRepo = enrollmentRepo;
        _markRepo = markRepo;
    }
    /*
 * CURRENT IMPLEMENTATION — In-Memory (ConcurrentDictionary)
 * We manually pre-fetch all collections and use Join + GroupBy to simulate
 * EF Core's Include behavior since we have no real query engine.
 *
 * IF THIS WERE A REAL DATABASE — Best Practice with EF Core:
 *
 * Instead of multiple round-trips to the DB, we would use a single query
 * with Include + ThenInclude to load all related data eagerly:
 *
 * Single Student Report:
 * ---------------------------------------------------------------
 * var report = await _context.Students
 *     .Where(s => s.Id == studentId)
 *     .Include(s => s.Enrollments)
 *         .ThenInclude(e => e.Class)
 *     .Include(s => s.Marks)
 *     .FirstOrDefaultAsync();
 *
 * All Students Report:
 * ---------------------------------------------------------------
 * var reports = await _context.Students
 *     .Include(s => s.Enrollments)
 *         .ThenInclude(e => e.Class)
 *     .Include(s => s.Marks)
 *     .AsNoTracking()           // no change tracking needed — read-only query
 *     .ToListAsync();
 *
 * Why this is optimal for a real DB:
 * ---------------------------------------------------------------
 * 1. Single SQL query with JOINs — no N+1 problem
 *    (N+1 = 1 query for students + N queries for each student's data)
 *
 * 2. AsNoTracking() — skips EF change tracking overhead
 *    since we are only reading, not updating
 *
 * 3. ThenInclude chains the nested relationship in one shot:
 *    Student → Enrollments → Class (3 levels in one query)
 *
 * 4. FirstOrDefaultAsync / ToListAsync — fully async,
 *    no thread blocking on DB I/O
 *
 * The current in-memory approach pre-fetches everything manually
 * to achieve the same result — one pass per collection,
 * then Join + Dictionary lookup to avoid nested loops.
 */
    public (object? Result, string? Error) GetStudentReport(int? studentId)
    {
        var allEnrollments = _enrollmentRepo.GetAll().ToList();
        var allMarks = _markRepo.GetAll().ToList();
        var allClasses = _classRepo.GetAll().ToDictionary(c => c.Id);

        var allReports = _studentRepo.GetAll()
            .Where(s => studentId == null || s.Id == studentId)
            .Select(student => BuildReport(student, allEnrollments, allMarks, allClasses))
            .ToList();

        if (studentId is not null && allReports.Count == 0)
            return (null, $"Student with id {studentId} does not exist.");

        return (allReports, null);
    }
    //public (object? Result, string? Error) GetStudentReport(int? studentId)
    //{
    //    var allEnrollments = _enrollmentRepo.GetAll()
    //        .Where(e => studentId == null || e.StudentId == studentId)
    //        .ToList();

    //    var allMarks = _markRepo.GetAll()
    //        .Where(m => studentId == null || m.StudentId == studentId)
    //        .ToList();

    //    var allClasses = _classRepo.GetAll().ToDictionary(c => c.Id);

    //    var allReports = _studentRepo.GetAll()
    //        .Where(s => studentId == null || s.Id == studentId)
    //        .Select(student => BuildReport(student, allEnrollments, allMarks, allClasses))
    //        .ToList();

    //    return (allReports, null);
    //}

    private StudentReportResponse BuildReport(
     Student student,
     List<Enrollment> allEnrollments,
     List<Mark> allMarks,
     Dictionary<int, SchoolClass> allClasses)
    {
        var enrolledClasses = allEnrollments
            .Where(e => e.StudentId == student.Id)
            .Select(e => allClasses.TryGetValue(e.ClassId, out var cls) ? cls : null)
            .Where(c => c != null)
            .ToList();

        var marksByClass = allMarks
            .Where(m => m.StudentId == student.Id)
            .GroupBy(m => m.ClassId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(m => m.Id).First()
            );

        var entries = enrolledClasses
            .Select(c => new ClassMarkEntry(
                c!.Id,
                c.Name,
                marksByClass.TryGetValue(c.Id, out var mark) ? mark.ExamMark : 0,
                marksByClass.TryGetValue(c.Id, out mark) ? mark.AssignmentMark : 0,
                marksByClass.TryGetValue(c.Id, out mark) ? mark.TotalMark : 0
            ))

            .ToList();

        var overall = entries.Count > 0
            ? Math.Round(entries.Average(e => (double)e.TotalMark), 2)
            : 0;

        return new StudentReportResponse(
            student.Id,
            $"{student.FirstName} {student.LastName}",
            entries,
            (decimal)overall);
    }
}

