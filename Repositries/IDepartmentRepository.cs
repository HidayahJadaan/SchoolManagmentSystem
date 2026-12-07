using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;
using static SchoolManagmentSystem.DTOs.DepartmentDTOs.DeparmentDTO;

namespace SchoolManagmentSystem.Repositries
{
    public interface IDepartmentRepository
    {
        object GetAllDepartments(string? search, string sortBy, int page, int pageSize);
        Departments? GetDepartmentById(int id);
        string AddDepartment(DepartmentDTOs.DeparmentDTO dto);
        string UpdateDepartment(DepartmentDTOs.DepartmentDTOUpdate dto);
        string DeleteDepartment(int id);

    }
}
