using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class StudentRepository : IStudentRepository
    {

        private readonly ApplicationDbContext _context;
        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //====================
        public object GetAllStudents(string? search, string? city, string sortBy, int page, int pageSize)
        {
            var query = _context.Students.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.StudentName.Contains(search) || x.Email.Contains(search));
            if (!string.IsNullOrEmpty(city))
                query = query.Where(x => x.City == city);

            if (sortBy.ToLower() == "name")
                query = query.OrderBy(x => x.StudentName);
            else
                query = query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }
        //======================
        public Students? GetStudentById(int id)
        {
            return _context.Students.FirstOrDefault(s => s.Id == id);
        }
        //=================================
        public string AddStudent(StudentDTO student) {

            _context.Students.Add(new Students
            {
                StudentName = student.StudentName,
                Class = student.Class,
                City = student.City,
                Age = student.Age,
                Email = student.Email,
                Phone = student.Phone,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DOB = student.DOB
            });
            _context.SaveChanges();
            return "Student added successfully";
        }
        //=============================================================
        public string UpdateStudent(StudentDTOUpdate student)
        {
            var existingStudent = _context.Students.FirstOrDefault(s => s.Id == student.Id);
            if (existingStudent == null)
            {
                return "Student not found";
            }
            existingStudent.StudentName = student.StudentName;
            existingStudent.Class = student.Class;
            existingStudent.City = student.City;
            existingStudent.Age = student.Age;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.FatherName = student.FatherName;
            existingStudent.MotherName = student.MotherName;
            existingStudent.DOB = student.DOB;

            _context.Students.Update(existingStudent);
            _context.SaveChanges();
            return "Student updated successfully";
        }

        //====================================
        public string DeleteStudent(int studentId)
        {
            var existingStudent = _context.Students.FirstOrDefault(s => s.Id == studentId);
            if (existingStudent == null)
            {
                return "Student not found";
            }
            _context.Students.Remove(existingStudent);
            _context.SaveChanges();
            return "Student deleted successfully";
        }







        //===================

    }

}
