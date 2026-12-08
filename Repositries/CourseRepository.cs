using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context) 
        {
            _context = context;
        }
        //=================================
        public object GetAllCourses(string? search, int? departmentId, string sortBy, int page, int pageSize) 
        {
            var query = _context.Courses.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Title.Contains(search));
            if (departmentId.HasValue)
                query = query.Where(x => x.DepartmentId == departmentId.Value);

            query = sortBy.ToLower() == "title" ? query.OrderBy(x => x.Title) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }
        //=================================

        public Course? GetCourseById(int id) 
        {

            return _context.Courses.FirstOrDefault(course => course.Id == id);

        }
        //===================================
        public string AddCourse(CourseDTOs dto)
        {
            _context.Courses.Add(
               new Course
               {
                   Title = dto.Title,
                   DepartmentId = dto.DepartmentId,
                   TeacherId = dto.TeacherId,
                   ClassroomId = dto.ClassroomId
               }
               );
            _context.SaveChanges();
            return "Course added successfully.";
        }
        //=====================================
        public string UpdateCourse(CourseDTOUpdate dto)
        {
            var course = _context.Courses
                .
                FirstOrDefault(cour => cour.Id == dto.Id);


                if (course == null) 
            {
                return "Course not found.";
            }

            course.Title = dto.Title;
            course.DepartmentId = dto.DepartmentId;

            course.TeacherId = dto.TeacherId;
            course.ClassroomId = dto.ClassroomId;

            _context.Courses.Update(course);
            _context.SaveChanges();
            return "Course updated successfully.";


        }
        //======================================
        public string DeleteCourse(int id) 
        {

            var course = _context.Courses.FirstOrDefault(cour => cour.Id == id);
            if (course == null)
            {
                return "Course not found.";
            }
            _context.Courses.Remove(course);
            _context.SaveChanges();
            return "Course deleted successfully.";
        }

        //====================
    }
}
