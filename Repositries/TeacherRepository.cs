using Microsoft.EntityFrameworkCore;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class TeacherRepository : ITeacherRepository
    { 
        private readonly ApplicationDbContext _context;
        public TeacherRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //============================
        public object GetAllTeachers(string? search, int? departmentId, string sortBy, int page, int pageSize)
        {
            var query = _context.Teachers.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.Contains(search) || x.Email.Contains(search));
            if (departmentId.HasValue)
                query = query.Where(x => x.DepartmentId == departmentId.Value);

            query = sortBy.ToLower() == "name" ? query.OrderBy(x => x.Name) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }

        //================================

        public Teacher? GetTeacherById(int id)
        {
            return _context.Teachers.FirstOrDefault(x => x.Id == id);
        }
        //=============================================

        public string AddTeacher(TeacherDTO dto) {

            _context.Teachers.Add(
                new Teacher
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    DepartmentId = dto.DepartmentId
                }
                );
            _context.SaveChanges();
            return "Teacher added successfully";
        }
        //========================================
        public string updateTeacher(TeacherDTOUpdate dto)
        {
            var data = _context.Teachers.FirstOrDefault(x => x.Id == dto.Id);
            if (data == null)
                return "Teacher not found";
            data.Name = dto.Name;
            data.Email = dto.Email;
            data.DepartmentId = dto.DepartmentId;
            _context.Teachers.Update(data);
            _context.SaveChanges();
            return "Teacher updated successfully";
        }
        //=========================================
        public string deleteTeacher(int id)
        {
            var data = _context.Teachers.FirstOrDefault(x => x.Id == id);
            if (data == null) return "Teacher not found";
            _context.Teachers.Remove(data);
            _context.SaveChanges();
            return "Teacher deleted successfully";
        }



    }
}
