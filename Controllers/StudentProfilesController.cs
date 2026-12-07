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
    public class StudentProfilesController : ControllerBase
    {
        private readonly IStudentProfileRepository _repo;
        public StudentProfilesController(IStudentProfileRepository repo) { _repo = repo; }

        [HttpGet]
        public IActionResult GetAll(string? search = null, int? studentId = null, string sortBy = "id", int page = 1, int pageSize = 10)
        {
           
       return Ok(_repo.GetAllStudentProfiles(search, studentId, sortBy, page, pageSize));
        }
        //======================

        [HttpGet("GetStudentProfileById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetStudentProfileById(id);
            if (data == null) return NotFound("Profile not found");
            return Ok(data);
        }
        //========================

        [HttpPost("AddStudentProfile")]
        [Authorize(Roles = "Admin,Student")]
        public IActionResult Create([FromBody] StudentProfileDTO dto)
        {
        return Ok(_repo.AddStudentProfile(dto));
           
        }
        //=============================================

        [HttpPut("UpdateStudentProfile")]
        [Authorize(Roles = "Admin,Student")]
        public IActionResult Update([FromBody] StudentProfileDTOUpdate dto)
        { 
       return  Ok(_repo.UpdateStudentProfile(dto));
        }
        //================================
        [HttpDelete("DeleteStudentProfile/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        { 
       return Ok(_repo.DeleteStudentProfile(id));
        }
    








}
}
