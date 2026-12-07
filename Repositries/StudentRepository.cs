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
        public List<Students> GetAllStudents()
        {
            return _context.Students.ToList();
        }
        //======================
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









//===================

}

}
