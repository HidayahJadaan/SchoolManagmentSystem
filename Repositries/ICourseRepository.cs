using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface ICourseRepository
    {

        object GetAllCourses(string?search, int?departmentId, string sortBy, int page, int pageSize );

        Course? GetCourseById(int id);

        string AddCourse(CourseDTOs course);
        string UpdateCourse(CourseDTOUpdate dto);
        string DeleteCourse(int id);




    }
}
