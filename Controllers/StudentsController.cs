using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Repositries;

namespace SchoolManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentsRepo;

        public StudentsController(IStudentRepository studentsRepo)
        {
            _studentsRepo = studentsRepo;
        }

        //================================

        [HttpGet]
        public IActionResult GetAllStudents(string? search = null, string? city = null, string sortBy = "id", int page = 1, int pageSize = 10)
        {
            return Ok(_studentsRepo.GetAllStudents(search, city, sortBy, page, pageSize));
        }
        //=======================================
        [HttpGet("GetStudentById/{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _studentsRepo.GetStudentById(id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            return Ok(student);
        }


        //=============================================
        [HttpPost("AddStudent")]
        public IActionResult AddStudent([FromBody] StudentDTO student)
        {
            var result = _studentsRepo.AddStudent(student);
            return Ok(result);
        }

        //===============================
        [HttpPut("UpdateStudent")]
        public IActionResult UpdateStudent([FromBody] StudentDTOUpdate student)
        {
            var result = _studentsRepo.UpdateStudent(student);
            return Ok(result);
        }

        //====================================
        [HttpDelete("DeleteStudent/{studentId}")]
        public IActionResult DeleteStudent(int studentId)
        {
            var result = _studentsRepo.DeleteStudent(studentId);
            return Ok(result);
        }

    }
}
