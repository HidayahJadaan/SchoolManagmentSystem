using Microsoft.EntityFrameworkCore;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SchoolManagmentSystem.Repositries
{
    public class AssignmentRepository : IAssignmentRepository
    {

      private readonly ApplicationDbContext _context;
    
    public AssignmentRepository(ApplicationDbContext context) 
    {
        _context = context;
    }

        public object GetAllAssignments(string? search, int? courseId, string sortBy, int page, int pageSize) 
        {
        var query = _context.Assignments.AsQueryable();
        if (!string.IsNullOrEmpty(search)) query = query.Where(x => x.Title.Contains(search));
        if (courseId.HasValue) query = query.Where(x => x.CourseId == courseId.Value);

        query = sortBy.ToLower() == "duedate" ? query.OrderBy(x => x.DueDate) : query.OrderBy(x => x.Id);

        int totalItems = query.Count();
        var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new { totalItems, page, pageSize, items };
    }

        //=========================
        public Assignment? GetAssignmentById(int id) 
        {
            return _context.Assignments.FirstOrDefault(
                ass => ass.Id == id
                );
        }
        //=============================
        public string AddAssignment(AssignmentDTOs dto) 
        {
            _context.Assignments.Add(
                new Assignment
                {
                    Title = dto.Title,
                    DueDate = dto.DueDate,
                    CourseId = dto.CourseId

                }
                );

            _context.SaveChanges();

            return "Assignment added successfully";
        }

        //================================
        public string UpdateAssignment(AssignmentDTOUpdate dto)
        {
            var assignement = _context.Assignments.FirstOrDefault(ass=>ass.Id == dto.Id);

            if (assignement == null) 
            {
                return "Assignment Not FOnd";
            }

            assignement.Title = dto.Title;
            assignement.DueDate = dto.DueDate;
            assignement.CourseId = dto.CourseId;
            _context.Assignments.Update(assignement);
            _context.SaveChanges();

            return "Assignment updated successfully";
        }

        //===================================
        public string DeleteAssignment(int id) 
        {

            var deleted = _context.Assignments.FirstOrDefault(x => x.Id == id);
            if (deleted == null)
            { 
                return "Assignment not found";
            }
            _context.Assignments.Remove(deleted);
            _context.SaveChanges();

            return "Assignment deleted successfully";

        }




    }
}
