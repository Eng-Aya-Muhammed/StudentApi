using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Domain.Models;

namespace StudentApi.Application.Mapping;

public class EnrollmentMappingProfile : Profile
{
    public EnrollmentMappingProfile()
    {
        CreateMap<Enrollment, EnrollmentResponse>();
    }
}