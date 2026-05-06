using FastEndpoints;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Students;

public class DeleteStudentEndpoint : EndpointWithoutRequest
{
    private readonly IStudentService _service;
    public DeleteStudentEndpoint(IStudentService service) => _service = service;

    public override void Configure()
    {
        Delete("/api/students/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var (success, error) = _service.Delete(Route<int>("id"));
        if (!success)
        {
            HttpContext.Response.StatusCode = 404;
            await HttpContext.Response.WriteAsJsonAsync(new { error }, ct);
            return;
        }
        HttpContext.Response.StatusCode = 204;
        await HttpContext.Response.CompleteAsync();
    }
}