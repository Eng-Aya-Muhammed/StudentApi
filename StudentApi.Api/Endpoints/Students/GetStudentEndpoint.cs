using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Students;

public class GetStudentEndpoint : EndpointWithoutRequest<object>
{
    private readonly IStudentService _service;
    public GetStudentEndpoint(IStudentService service) => _service = service;

    public override void Configure()
    {
        Get("/api/students/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = _service.GetById(Route<int>("id"));
        if (result is null)
        {
            HttpContext.Response.StatusCode = 404;
            await HttpContext.Response.WriteAsJsonAsync(new { error = "Student not found." }, ct);
            return;
        }
        HttpContext.Response.StatusCode = 200;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}