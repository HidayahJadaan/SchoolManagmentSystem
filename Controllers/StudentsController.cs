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

        [HttpGet("GetAllStudents")]
        public IActionResult GetAllStudents()
        {
            var students = _studentsRepo.GetAllStudents();
            return Ok(students);
        }
        //=======================================
        [HttpPost("AddStudent")]
        public IActionResult AddStudent([FromBody] StudentDTO student)
        {
            var result = _studentsRepo.AddStudent(student);
            return Ok(result);
        }

//===============================



    }
}
