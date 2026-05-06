using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Classes;

public class CreateClassEndpoint : Endpoint<CreateClassRequest, ClassResponse>
{
    private readonly IClassService _service;
    public CreateClassEndpoint(IClassService service) => _service = service;

    public override void Configure()
    {
        Post("/api/classes");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateClassRequest req, CancellationToken ct)
    {
        var result = _service.Create(req);
        HttpContext.Response.StatusCode = 201;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}