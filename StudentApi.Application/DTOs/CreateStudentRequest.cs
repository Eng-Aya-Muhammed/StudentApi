namespace StudentApi.Application.DTOs;

public record CreateStudentRequest(string FirstName, string LastName, int Age);