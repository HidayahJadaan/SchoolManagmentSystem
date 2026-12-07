using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IStudentRepository
    {
       object GetAllStudents(string? search, string? city, string sortBy, int page, int pageSize);
        Students? GetStudentById(int id);
        string AddStudent(StudentDTO student);
        string UpdateStudent(StudentDTOUpdate student);
        string DeleteStudent(int studentId);
    }
}
