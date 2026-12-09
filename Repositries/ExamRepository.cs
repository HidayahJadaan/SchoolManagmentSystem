using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class ExamRepository : IExamRepository
    {

        private readonly ApplicationDbContext _context;

        public ExamRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //===========================================
        public object GetAllExams(string? search, int? courseId, string sortBy, int page, int pageSize)
        {
            var query = _context.Exams.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Title.Contains(search));
            }

            if (courseId.HasValue)
            {
                query = query.Where(x => x.CourseId == courseId.Value);
            }

            if (sortBy.ToLower() == "date")
            {
                query = query.OrderBy(x => x.ExamDate);
            }
            else
            {
                query = query.OrderBy(x => x.Id);
            }

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return new { totalItems, page, pageSize, items };
        }
        //============================================
        public Exam? GetExamById(int id)
        {
            return _context.Exams.FirstOrDefault(x => x.Id == id);
        }
        //=============================================
        public string AddExam(ExamDTOs dto)
        {
            bool courseExists = _context.Courses.Any(c => c.Id == dto.CourseId);
            if (courseExists == false)
            {
                return "CourseId does not exist";
            }

            Exam data = new Exam();
            data.Title = dto.Title;
            data.ExamDate = dto.ExamDate;
            data.TotalMarks = dto.TotalMarks;
            data.CourseId = dto.CourseId;

            _context.Exams.Add(data);
            _context.SaveChanges();

            return "Exam added successfully";
        }
        //===============================================
        public string UpdateExam(ExamDTOUpdate dto)
        {
            var data = _context.Exams.FirstOrDefault(x => x.Id == dto.Id);
            if (data == null)
            {
                return "Exam not found";
            }

            bool courseExists = _context.Courses.Any(c => c.Id == dto.CourseId);
            if (courseExists == false)
            {
                return "CourseId does not exist";
            }

            data.Title = dto.Title;
            data.ExamDate = dto.ExamDate;
            data.TotalMarks = dto.TotalMarks;
            data.CourseId = dto.CourseId;

            _context.Exams.Update(data);
            _context.SaveChanges();

            return "Exam updated successfully";
        }
        //====================================
        public string DeleteExam(int id)
        {
            var data = _context.Exams.FirstOrDefault(x => x.Id == id);
            if (data == null)
            {
                return "Exam not found";
            }

            _context.Exams.Remove(data);
            _context.SaveChanges();

            return "Exam deleted successfully";
        }

    }
}
