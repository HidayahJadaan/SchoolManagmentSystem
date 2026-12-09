using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class GradeRepository : IGradeRepository
    {

        private readonly ApplicationDbContext _context;
        public GradeRepository(ApplicationDbContext context) { _context = context; }

        public object GetAllGrades(int? studentId, int? assignmentId, string sortBy, int page, int pageSize)
        {
            var query = _context.Grades.AsQueryable();
            if (studentId.HasValue) query = query.Where(x => x.StudentId == studentId.Value);
            if (assignmentId.HasValue) query = query.Where(x => x.AssignmentId == assignmentId.Value);

            query = sortBy.ToLower() == "score" ? query.OrderByDescending(x => x.Score) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }

        //====================================
        public Grade? GetGradeById(int id) { 
            return _context.Grades.FirstOrDefault(x => x.Id == id);
        }


        //==================================
        public string AddGrade(GradeDTOs dto)
        {
            _context.Grades.Add(new Grade { 
                StudentId = dto.StudentId,
                AssignmentId = dto.AssignmentId,
                Score = dto.Score 
            });
            _context.SaveChanges();
            return "Grade added successfully";
        }

        //================================
        public string UpdateGrade(GradeDTOUpdate dto)
        {
            var data = _context.Grades.FirstOrDefault(x => x.Id == dto.Id);
            if (data == null) { 
                return "Grade not found";
            }
            bool studentExists = _context.Students.Any(s => s.Id == dto.StudentId);
            if (studentExists == false)
            {
                return "StudentId does not exist";
            }

            bool assignmentExists = _context.Assignments.Any(a => a.Id == dto.AssignmentId);
            if (assignmentExists == false)
            {
                return "AssignmentId does not exist";
            }
            data.StudentId = dto.StudentId;
            data.AssignmentId = dto.AssignmentId;
            data.Score = dto.Score;
            _context.Grades.Update(data);
            _context.SaveChanges();
            return "Grade updated successfully";
        }
        //============================
        public string DeleteGrade(int id)
        {
            var data = _context.Grades.FirstOrDefault(x => x.Id == id);
            if (data == null)
            { 
            return "Grade not found";
            }

            _context.Grades.Remove(data);
            _context.SaveChanges();
            return "Grade deleted successfully";
        }


    }
}
