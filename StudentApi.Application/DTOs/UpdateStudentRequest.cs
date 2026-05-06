namespace StudentApi.Application.DTOs;

public record UpdateStudentRequest(string FirstName, string LastName, int Age);