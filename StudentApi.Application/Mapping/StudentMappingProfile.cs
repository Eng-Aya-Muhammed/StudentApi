using AutoMapper;
using StudentApi.Application.DTOs;
using StudentApi.Domain.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentApi.Application.Mapping;

public class StudentMappingProfile : Profile
{
    public StudentMappingProfile()
    {
        CreateMap<CreateStudentRequest, Student>();
        CreateMap<UpdateStudentRequest, Student>();
        CreateMap<Student, StudentResponse>();
    }
}