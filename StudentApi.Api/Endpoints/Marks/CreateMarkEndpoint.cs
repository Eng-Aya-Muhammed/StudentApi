using FastEndpoints;
using Microsoft.AspNetCore.Http;
using StudentApi.Application.DTOs;
using StudentApi.Application.Interfaces;

namespace StudentApi.Api.Endpoints.Marks;

public class CreateMarkEndpoint : Endpoint<CreateMarkRequest, object>
{
    private readonly IMarkService _service;
    public CreateMarkEndpoint(IMarkService service) => _service = service;

    public override void Configure()
    {
        Post("/api/marks");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateMarkRequest req, CancellationToken ct)
    {
        var (result, error) = _service.RecordMark(req);
        if (error is not null)
        {
            var code = error.Contains("not enrolled") ? 422 : 404;
            HttpContext.Response.StatusCode = code;
            await HttpContext.Response.WriteAsJsonAsync(new { error }, ct);
            return;
        }
        HttpContext.Response.StatusCode = 201;
        await HttpContext.Response.WriteAsJsonAsync(result, ct);
    }
}