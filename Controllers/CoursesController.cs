using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Repositries;

namespace SchoolManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {

        private readonly ICourseRepository _courseRepo;

        public CoursesController(ICourseRepository courseRepo)
        {
            _courseRepo = courseRepo;
        }

        //=============================
        [HttpGet]
        public IActionResult GetAll(string? search = null, int? departmentId = null, string sortBy = "id", int page = 1, int pageSize = 10) 
        {
            var courses = _courseRepo.GetAllCourses(search, departmentId, sortBy, page, pageSize);
            return Ok(courses);
        }
        //============================
        [HttpGet("GetCourseById/{id}")]
        public IActionResult GetById(int id)
        {
            var course = _courseRepo.GetCourseById(id);
            if(course == null)
                return NotFound($"Course with ID {id} not found.");

            return Ok(course);
        }

        //===========================
        [HttpPost("AddCourse")]
        [Authorize(Roles = "Admin, Teacher")]
        public IActionResult CreateCourse([FromBody] CourseDTOs dto) 
        {

            return Ok(
                _courseRepo.AddCourse(dto)
            );

        }
        //==================
        [HttpPut("UpdateCourse")]
        [Authorize(Roles = "Admin, Teacher")]
        public IActionResult UpdateCourse([FromBody] CourseDTOUpdate dto)
        {
            return Ok(
                _courseRepo.UpdateCourse(dto)
            );
        }

        //===========================
        [HttpDelete("DeleteCourse/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteCourse(int id)
        {
            return Ok(
                _courseRepo.DeleteCourse(id)
            );
        }







    }
}
