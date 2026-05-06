using FastEndpoints;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Classes;

public class GetAllClassesEndpoint : Endpoint<GetAllClassesRequest, object>
{
    private readonly IClassService _service;
    public GetAllClassesEndpoint(IClassService service) => _service = service;

    public override void Configure()
    {
        Get("/api/classes");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAllClassesRequest req, CancellationToken ct)
    {
        var page = req.Page < 1 ? 1 : req.Page;
        var pageSize = Math.Min(req.PageSize < 1 ? 10 : req.PageSize, 100);
        var result = _service.GetAll(page, pageSize, req.Name, req.Teacher);
        HttpContext.Response.StatusCode = 200;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}