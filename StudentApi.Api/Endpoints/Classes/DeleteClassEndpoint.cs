using FastEndpoints;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Classes;

public class DeleteClassEndpoint : EndpointWithoutRequest
{
    private readonly IClassService _service;
    public DeleteClassEndpoint(IClassService service) => _service = service;

    public override void Configure()
    {
        Delete("/api/classes/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        var (success, error) = _service.Delete(id);
        if (!success)
        {
            HttpContext.Response.StatusCode = 404;
            await HttpContext.Response.WriteAsJsonAsync(new { error = error }, ct);
            return;
        }
        HttpContext.Response.StatusCode = 204;
        await HttpContext.Response.CompleteAsync();
    }
}