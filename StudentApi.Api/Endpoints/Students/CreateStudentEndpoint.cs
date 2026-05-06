using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Students;

public class CreateStudentEndpoint : Endpoint<CreateStudentRequest, object>
{
    private readonly IStudentService _service;
    public CreateStudentEndpoint(IStudentService service) => _service = service;

    public override void Configure()
    {
        Post("/api/students");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateStudentRequest req, CancellationToken ct)
    {
        var result = _service.Create(req);
        HttpContext.Response.StatusCode = 201;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}