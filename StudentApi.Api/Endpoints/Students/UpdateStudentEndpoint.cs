using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Students;

public class UpdateStudentEndpoint : Endpoint<UpdateStudentRequest, object>
{
    private readonly IStudentService _service;
    public UpdateStudentEndpoint(IStudentService service) => _service = service;

    public override void Configure()
    {
        Put("/api/students/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateStudentRequest req, CancellationToken ct)
    {
        var (result, error) = _service.Update(Route<int>("id"), req);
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