using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class ClassroomRepository :IClassroomRepository
    {

        private readonly ApplicationDbContext _context;

        public ClassroomRepository(ApplicationDbContext context) 
        {
            _context = context;
        }
        //========================================

        public object GetAllClassrooms(string? search, int? minCapacity, string sortBy, int page, int pageSize)
        {
            var query = _context.Clsrooms.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.RoomNumber.Contains(search));
            if (minCapacity.HasValue)
                query = query.Where(x => x.Capacity >= minCapacity.Value);

            query = sortBy.ToLower() == "capacity" ? query.OrderBy(x => x.Capacity) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }
        //========================

        public Classroom? GetClassroomById(int id)
        { 
         return _context.Clsrooms.FirstOrDefault(x => x.Id == id);
        } 


//================================
        public string AddClassroom(ClassroomDTOs dto)
        {
            _context.Clsrooms.Add(new Classroom { RoomNumber = dto.RoomNumber, Capacity = dto.Capacity });
            _context.SaveChanges();
            return "Classroom added successfully";
        }

//==========================
        public string UpdateClassroom(ClassroomDTOUpdate dto)
        {
            var data = _context.Clsrooms.FirstOrDefault(x => x.Id == dto.Id);
            if (data == null) return "Classroom not found";
            data.RoomNumber = dto.RoomNumber;
            data.Capacity = dto.Capacity;
            _context.Clsrooms.Update(data);
            _context.SaveChanges();
            return "Classroom updated successfully";
        }
//==========================
        public string DeleteClassroom(int id)
        {
            var data = _context.Clsrooms.FirstOrDefault(x => x.Id == id);
            if (data == null) return "Classroom not found";
            _context.Clsrooms.Remove(data);
            _context.SaveChanges();
            return "Classroom deleted successfully";
        }





    }
}
