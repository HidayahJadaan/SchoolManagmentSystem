using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IStudentProfileRepository
    {

        object GetAllStudentProfiles(string? search, int? studentId, string sortBy, int page, int pageSize);
        StudentProfile? GetStudentProfileById(int id);
        string AddStudentProfile(StudentProfileDTO dto);
        string UpdateStudentProfile(StudentProfileDTOUpdate dto);
        string DeleteStudentProfile(int id);





    }
}
