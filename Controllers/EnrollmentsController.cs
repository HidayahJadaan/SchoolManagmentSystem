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
    public class EnrollmentsController : ControllerBase
    {

        private readonly IEnrollmentRepository _repo;
        public EnrollmentsController(IEnrollmentRepository repo) { _repo = repo; }

        [HttpGet]
        public IActionResult GetAll(int? studentId = null, int? courseId = null, string sortBy = "id", int page = 1, int pageSize = 10)
        { 
        
           return Ok(_repo.GetAllEnrollments(studentId, courseId, sortBy, page, pageSize));
        }
        //===================================

        [HttpGet("GetEnrollmentById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetEnrollmentById(id);
            if (data == null) return NotFound("Enrollment not found");
            return Ok(data);
        }
        //===================================
        [HttpPost("AddEnrollment")]
        [Authorize(Roles = "Admin,Student")]
        public IActionResult Create([FromBody] EnrollmentDTO dto)
        { 
            return Ok(_repo.AddEnrollment(dto));
        }
        //===================================
        [HttpPut("UpdateEnrollment")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update([FromBody] EnrollmentDTOUpdate dto)
        {
            return Ok(_repo.UpdateEnrollment(dto));
        }
        //======================================
        [HttpDelete("DeleteEnrollment/{id}")]
        [Authorize(Roles = "Admin,Student")]
        public IActionResult Delete(int id)
        { 
       return Ok(_repo.DeleteEnrollment(id));
        } 


    }






}
