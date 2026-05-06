using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Mapping;

public class ClassMappingProfile : Profile
{
    public ClassMappingProfile()
    {
        CreateMap<CreateClassRequest, SchoolClass>();
        CreateMap<SchoolClass, ClassResponse>();
    }
}