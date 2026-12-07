using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;

namespace SchoolManagmentSystem.Repositries
{
    public class StudentProfileRepository: IStudentProfileRepository
    {

        private readonly ApplicationDbContext _context;

        public StudentProfileRepository(ApplicationDbContext context) 
        {
            _context = context;
        }
        //=======================

        public object GetAllStudentProfiles(string? search, int? studentId, string sortBy, int page, int pageSize)
        {
            var query = _context.StudentProfiles.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Address.Contains(search));
            if (studentId.HasValue)
                query = query.Where(x => x.StudentId == studentId.Value);

            query = sortBy.ToLower() == "address" ? query.OrderBy(x => x.Address) : query.OrderBy(x => x.Id);

            int totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new { totalItems, page, pageSize, items };
        }
        //============================

        public StudentProfile? GetStudentProfileById(int id) 
        {
        return _context.StudentProfiles.FirstOrDefault(x => x.Id == id);
        }
        //============================
        public string AddStudentProfile(StudentProfileDTO dto)
        {
            _context.StudentProfiles.Add(new StudentProfile 
            { Address = dto.Address,
                
                StudentId = dto.StudentId });
            _context.SaveChanges();
            return "Profile added successfully";
        }
        //============================
        public string UpdateStudentProfile(StudentProfileDTOUpdate dto)
        {
            var data = _context.StudentProfiles.FirstOrDefault(x => x.Id == dto.Id);
            if (data == null)
                return "Profile not found";
            data.Address = dto.Address;
            data.StudentId = dto.StudentId;
            _context.StudentProfiles.Update(data);
            _context.SaveChanges();
            return "Profile updated successfully";
        }
        //==========================
        public string DeleteStudentProfile(int id)
        {
            var data = _context.StudentProfiles.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return "Profile not found";
            _context.StudentProfiles.Remove(data);
            _context.SaveChanges();
            return "Profile deleted successfully";
        }







    }
}
