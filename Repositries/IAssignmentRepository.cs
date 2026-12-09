using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IAssignmentRepository
    {
        object GetAllAssignments(string? search, int? courseId, string sortBy, int page, int pageSize);
        Assignment? GetAssignmentById(int id);
        string AddAssignment(AssignmentDTOs dto);
        string UpdateAssignment(AssignmentDTOUpdate dto);
        string DeleteAssignment(int id);

    }
}
