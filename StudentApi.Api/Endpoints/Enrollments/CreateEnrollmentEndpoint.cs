using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Enrollments;

public class CreateEnrollmentEndpoint : Endpoint<CreateEnrollmentRequest, object>
{
    private readonly IEnrollmentService _service;
    public CreateEnrollmentEndpoint(IEnrollmentService service) => _service = service;

    public override void Configure()
    {
        Post("/api/enrollments");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateEnrollmentRequest req, CancellationToken ct)
    {
        var (result, error) = _service.Enroll(req);
        if (error is not null)
        {
            var code = error.Contains("already enrolled") ? 409 : 404;
            HttpContext.Response.StatusCode = code;
            await HttpContext.Response.WriteAsJsonAsync(new { error }, ct);
            return;
        }
        HttpContext.Response.StatusCode = 201;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}