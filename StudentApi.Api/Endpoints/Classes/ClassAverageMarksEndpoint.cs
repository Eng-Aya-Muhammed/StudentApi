using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Classes;

public class ClassAverageMarksEndpoint : EndpointWithoutRequest<object>
{
    private readonly IMarkService _service;
    public ClassAverageMarksEndpoint(IMarkService service) => _service = service;

    public override void Configure()
    {
        Get("/api/classes/{classId}/average-marks");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var (result, error) = _service.GetClassAverage(Route<int>("classId"));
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