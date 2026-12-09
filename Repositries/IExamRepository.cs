using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public interface IExamRepository
    {
        object GetAllExams(string? search, int? courseId, string sortBy, int page, int pageSize);
        Exam? GetExamById(int id);
        string AddExam(ExamDTOs dto);
        string UpdateExam(ExamDTOUpdate dto);
        string DeleteExam(int id);

    }
}
