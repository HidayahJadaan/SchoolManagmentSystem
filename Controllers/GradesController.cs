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
    public class GradesController : ControllerBase
    {

        private readonly IGradeRepository _repo;
        public GradesController(IGradeRepository repo) { _repo = repo; }

        [HttpGet]
        public IActionResult GetAll(int? studentId = null, int? assignmentId = null, string sortBy = "id", int page = 1, int pageSize = 10)
        { 
         return   Ok(_repo.GetAllGrades(studentId, assignmentId, sortBy, page, pageSize));
        }
        //================================

        [HttpGet("GetGradeById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetGradeById(id);
            if (data == null) return NotFound("Grade not found");
            return Ok(data);
        }
        //=====================================

        [HttpPost("AddGrade")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create([FromBody] GradeDTOs dto)
        { 
        return    Ok(_repo.AddGrade(dto));
        }
        //===================================
        [HttpPut("UpdateGrade")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Update([FromBody] GradeDTOUpdate dto) => Ok(_repo.UpdateGrade(dto));

        [HttpDelete("DeleteGrade/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id) => Ok(_repo.DeleteGrade(id));
    }
}
