using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface ITeacherRepository
    {
        object GetAllTeachers(string? search,
            int?departmentId, string sortBy, int page, int pageSize);

        Teacher? GetTeacherById(int id);
        string AddTeacher(TeacherDTO dto);
        string updateTeacher(TeacherDTOUpdate dto);
        string deleteTeacher(int id);

    }
}
