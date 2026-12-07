using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagmentSystem.DTOs;
using SchoolManagmentSystem.Repositries;

namespace SchoolManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClassroomsController : ControllerBase
    {
        private readonly IClassroomRepository _repo;
        public ClassroomsController(IClassroomRepository repo) 
        { 
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll(string? search = null, int? minCapacity = null, string sortBy = "id", int page = 1, int pageSize = 10)
        {
            return Ok(_repo.GetAllClassrooms(search, minCapacity, sortBy, page, pageSize));
        }
//=========================================
        [HttpGet("GetClassroomById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetClassroomById(id);
            if (data == null) return NotFound("Classroom not found");
            return Ok(data);
        }
        //=================================
        [HttpPost("AddClassroom")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] ClassroomDTOs dto)
        {
            return Ok(_repo.AddClassroom(dto));
        }
        //=========================================
        [HttpPut("UpdateClassroom")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update([FromBody] ClassroomDTOUpdate dto)
        { 
        return Ok(_repo.UpdateClassroom(dto));
        }
        //==================================
        [HttpDelete("DeleteClassroom/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            return Ok(_repo.DeleteClassroom(id));
        }
    }
}
