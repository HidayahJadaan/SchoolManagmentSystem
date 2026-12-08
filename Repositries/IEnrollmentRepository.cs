using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IEnrollmentRepository
    {
        object GetAllEnrollments(int? studentId, int? courseId, string sortBy, int page, int pageSize);
        Enrollment? GetEnrollmentById(int id);
        string AddEnrollment(EnrollmentDTO dto);
        string UpdateEnrollment(EnrollmentDTOUpdate dto);
        string DeleteEnrollment(int id);

    }
}
