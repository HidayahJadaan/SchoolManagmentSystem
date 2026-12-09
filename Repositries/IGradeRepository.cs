using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IGradeRepository
    {

        object GetAllGrades(int? studentId, int? assignmentId, string sortBy, int page, int pageSize);
        Grade? GetGradeById(int id);
        string AddGrade(GradeDTOs dto);
        string UpdateGrade(GradeDTOUpdate dto);
        string DeleteGrade(int id);


    }
}
