using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IClassroomRepository
    {
        object GetAllClassrooms(string? search, int? minCapacity, string sortBy, int page, int pageSize);
        Classroom? GetClassroomById(int id);
        string AddClassroom(ClassroomDTOs dto);
        string UpdateClassroom(ClassroomDTOUpdate dto);
        string DeleteClassroom(int id);

    }
}
