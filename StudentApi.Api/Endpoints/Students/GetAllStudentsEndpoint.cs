using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Students;

public class GetAllStudentsEndpoint : Endpoint<GetAllStudentsRequest, object>
{
    private readonly IStudentService _service;
    public GetAllStudentsEndpoint(IStudentService service) => _service = service;

    public override void Configure()
    {
        Get("/api/students");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAllStudentsRequest req, CancellationToken ct)
    {
        var page = req.Page < 1 ? 1 : req.Page;
        var pageSize = Math.Min(req.PageSize < 1 ? 10 : req.PageSize, 100);
        var result = _service.GetAll(page, pageSize, req.Name, req.Age);
        HttpContext.Response.StatusCode = 200;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}