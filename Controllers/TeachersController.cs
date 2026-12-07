using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagmentSystem.Repositries;

namespace SchoolManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {

        private readonly ITeacherRepository _repo;

        public TeachersController(ITeacherRepository repo) 
        {
            _repo = repo;
        }
        //=====================
        [HttpGet]
        public IActionResult GetAllTeachers(string? search = null, int? departmentId = null, string sortBy = "id", int page = 1, int pageSize = 10)
        {
            var result = _repo.GetAllTeachers(search, departmentId, sortBy, page, pageSize);
            return Ok(result);
        }
        //===========================
        [HttpGet("GetTeacherById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetTeacherById(id);
            if (data == null)
                return NotFound("Teacher not found");
            return Ok(data);
        }
        //=====================
        [HttpPost("AddTeacher")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddTeacher([FromBody] DTOs.TeacherDTO dto)
        {
            var result = _repo.AddTeacher(dto);
            return Ok(result);
        }
        //=================================
        [HttpPut("UpdateTeacher/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateTeacher(int id, [FromBody] DTOs.TeacherDTOUpdate dto)
        {
            var result = _repo.updateTeacher(dto);
            return Ok(result);
        }
        //=================================
        [HttpDelete("DeleteTeacher/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteTeacher(int id)
        {
            var result = _repo.deleteTeacher(id);
            return Ok(result);
        }



    }
}
