using FastEndpoints;
using FastEndpoints.Swagger;
using StudentApi.Api.Middleware;
using StudentApi.Application.Interfaces;
using StudentApi.Application.Mapping;
using StudentApi.Application.Services;
using StudentApi.Infrastructure.Repositories;
using AutoMapper;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IStudentRepository, StudentRepository>();
builder.Services.AddSingleton<IClassRepository, ClassRepository>();
builder.Services.AddSingleton<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddSingleton<IMarkRepository, MarkRepository>();

builder.Services.AddAutoMapper(typeof(StudentMappingProfile).Assembly); 
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IMarkService, MarkService>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddFastEndpoints();
builder.Services.SwaggerDocument(o =>
{
    o.AutoTagPathSegmentIndex = 2;
});
var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseFastEndpoints(c =>
{
    c.Errors.ResponseBuilder = (failures, ctx, statusCode) => new
    {
        statusCode,
        errors = failures
            .GroupBy(f => f.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray())
    };
});

app.UseSwaggerGen();
app.Run();