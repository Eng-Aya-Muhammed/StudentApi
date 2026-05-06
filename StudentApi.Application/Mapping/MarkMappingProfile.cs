using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Mapping;

public class MarkMappingProfile : Profile
{
    public MarkMappingProfile()
    {
        CreateMap<Mark, MarkResponse>();
    }
}