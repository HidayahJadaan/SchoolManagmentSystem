using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IStudentRepository
    {
        List<Students> GetAllStudents();
        string AddStudent(StudentDTO student);

    }
}
