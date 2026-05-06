using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Students;

public class StudentReportEndpoint : Endpoint<StudentReportRequest, object>
{
    private readonly IReportService _service;
    public StudentReportEndpoint(IReportService service) => _service = service;

    public override void Configure()
    {
        Get("/api/students/report");
        AllowAnonymous();
    }

    public override async Task HandleAsync(StudentReportRequest req, CancellationToken ct)
    {
        var studentId = HttpContext.Request.Query.ContainsKey("studentId")
                ? int.Parse(HttpContext.Request.Query["studentId"]!)
                : (int?)null;

        var (result, error) = _service.GetStudentReport(studentId);
        if (error is not null)
        {
            HttpContext.Response.StatusCode = 404;
            await HttpContext.Response.WriteAsJsonAsync(new { error }, ct);
            return;
        }

        HttpContext.Response.StatusCode = 200;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}