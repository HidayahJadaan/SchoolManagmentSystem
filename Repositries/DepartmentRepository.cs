using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class DepartmentRepository : IDepartmentRepository 
    {

        private readonly ApplicationDbContext _context;
        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //=================================

        public object GetAllDepartments(string? search, string sortBy, int page, int pageSize)
        {
            var query = _context.Departments.AsQueryable();
            if (!string.IsNullOrEmpty(search))

                query = query.Where(x => x.Name.Contains(search));
            query = sortBy.ToLower() == "name" ? query.OrderBy(x => x.Name) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };

        }
        //==============================
        public Departments? GetDepartmentById(int id)
        {

            return _context.Departments.FirstOrDefault(d => d.Id == id);

        }
        //=============================

        public string AddDepartment(DepartmentDTOs.DeparmentDTO dto)
        {
            _context.Departments.Add(new Departments
            {
                Name = dto.Name,
            });
            _context.SaveChanges();
            return "Department added successfully";
        }
        //=============================
        public string UpdateDepartment(DepartmentDTOs.DepartmentDTOUpdate dto)
        {
            var data = _context.Departments.FirstOrDefault(x => x.Id == dto.Id);
            if (data == null) return "Department not found";
            data.Name = dto.Name;
            _context.Departments.Update(data);
            _context.SaveChanges();
            return "Department updated successfully";


        }
        //============================
        public string DeleteDepartment(int id)
        {

            var data = _context.Departments.FirstOrDefault(x => x.Id == id);
            if (data == null) return "Department not found";
            _context.Departments.Remove(data);
            _context.SaveChanges();
            return "Department deleted successfully";

        }
        //==============================




















    }
}
