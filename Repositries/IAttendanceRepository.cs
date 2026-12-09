using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IAttendanceRepository
    {
        object GetAllAttendances(int? studentId, int? courseId, bool? isPresent, string sortBy, int page, int pageSize);
        Attendence? GetAttendanceById(int id);
        string AddAttendance(AttendanceDTOs dto);
        string UpdateAttendance(AttendanceDTOUpdate dto);
        string DeleteAttendance(int id);

    }
}
