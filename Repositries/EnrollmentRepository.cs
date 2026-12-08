using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;
        public EnrollmentRepository(ApplicationDbContext context)
        { 
            _context = context; 
        }

        public object GetAllEnrollments(int? studentId, int? courseId, string sortBy, int page, int pageSize)
        {
            var query = _context.Enrollments.AsQueryable();
            if (studentId.HasValue) query = query.Where(x => x.StudentId == studentId.Value);
            if (courseId.HasValue) query = query.Where(x => x.CourseId == courseId.Value);

            query = sortBy.ToLower() == "date" ? query.OrderByDescending(x => x.EnrolledDate) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }
        //========================================
        public Enrollment? GetEnrollmentById(int id)
        {
            return _context.Enrollments.FirstOrDefault(x => x.Id == id);
        }
        //======================================
        public string AddEnrollment(EnrollmentDTO dto)
        {
            _context.Enrollments.Add(
                new Enrollment 
                { StudentId = dto.StudentId,
                    CourseId = dto.CourseId,
                    EnrolledDate = DateTime.Now }
                );

            _context.SaveChanges();
            return "Enrollment added successfully";
        }
        //==================================
        public string UpdateEnrollment(EnrollmentDTOUpdate dto)
        {
            var enrol = _context.Enrollments.FirstOrDefault(x => x.Id == dto.Id);
            if (enrol == null) 
                return "Enrollment not found";


            enrol.StudentId = dto.StudentId;
            enrol.CourseId = dto.CourseId;
            _context.Enrollments.Update(enrol);
            _context.SaveChanges();
            return "Enrollment updated successfully";
        }
        //=====================================
        public string DeleteEnrollment(int id)
        {
            var enrol = _context.Enrollments.FirstOrDefault(x => x.Id == id);
            if (enrol == null)
                return "Enrollment not found";


            _context.Enrollments.Remove(enrol);
            _context.SaveChanges();
            return "Enrollment deleted successfully";
        }







    }
}
