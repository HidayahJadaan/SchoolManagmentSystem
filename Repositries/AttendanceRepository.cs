using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly ApplicationDbContext _context;
        public AttendanceRepository(ApplicationDbContext context) 
        {
            _context = context;
        }
        //====================================
        public object GetAllAttendances(int? studentId, int? courseId, bool? isPresent, string sortBy, int page, int pageSize)
        {
            var query = _context.attendences.AsQueryable();
            if (studentId.HasValue) query = query.Where(x => x.StudentId == studentId.Value);
            if (courseId.HasValue) query = query.Where(x => x.CourseId == courseId.Value);
            if (isPresent.HasValue) query = query.Where(x => x.IsPresent == isPresent.Value);

            query = sortBy.ToLower() == "date" ? query.OrderByDescending(x => x.Date) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }
        //==========================================================
        public Attendence? GetAttendanceById(int id)
        { 
          return  _context.attendences.FirstOrDefault(x => x.Id == id);
        } 
        //=============================================
        public string AddAttendance(AttendanceDTOs dto)
        {
            _context.attendences.Add(new Attendence
            { StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                Date = dto.Date,
                IsPresent = dto.IsPresent 
            });
            _context.SaveChanges();
            return "Attendance added successfully";
        }
        //=====================================
        public string UpdateAttendance(AttendanceDTOUpdate dto)
        {
            var newAttendent = _context.attendences.FirstOrDefault(x => x.Id == dto.Id);
            if (newAttendent == null)
            { 
                return "Attendance not found";
            }
            newAttendent.StudentId = dto.StudentId;
            newAttendent.CourseId = dto.CourseId;
            newAttendent.Date = dto.Date;
            newAttendent.IsPresent = dto.IsPresent;
            _context.attendences.Update(newAttendent);
            _context.SaveChanges();
            return "Attendance updated successfully";
        }
        //==========================================
        public string DeleteAttendance(int id)
        {
            var deleted = _context.attendences.FirstOrDefault(x => x.Id == id);
            if (deleted == null)
            { 
                return "Attendance not found";
            }
            _context.attendences.Remove(deleted);
            _context.SaveChanges();
            return "Attendance deleted successfully";
        }


    }
}
