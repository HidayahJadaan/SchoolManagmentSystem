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
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentRepository _repo;
        public AssignmentsController(IAssignmentRepository repo) { _repo = repo; }

        [HttpGet]
        public IActionResult GetAll(string? search = null, int? courseId = null, string sortBy = "id", int page = 1, int pageSize = 10)
            => Ok(_repo.GetAllAssignments(search, courseId, sortBy, page, pageSize));

        [HttpGet("GetAssignmentById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetAssignmentById(id);
            if (data == null) return NotFound("Assignment not found");
            return Ok(data);
        }

        [HttpPost("AddAssignment")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create([FromBody] AssignmentDTOs dto) => Ok(_repo.AddAssignment(dto));

        [HttpPut("UpdateAssignment")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Update([FromBody] AssignmentDTOUpdate dto) => Ok(_repo.UpdateAssignment(dto));

        [HttpDelete("DeleteAssignment/{id}")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Delete(int id) => Ok(_repo.DeleteAssignment(id));




    }
}
